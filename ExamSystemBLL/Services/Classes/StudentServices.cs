using ExamSystemBLL.DTOs.StudentDtos;
using ExamSystemBLL.Services.Interfaces;
using ExamSystemDAL.Models;
using ExamSystemDAL.Reposatory.interfaces;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;

namespace ExamSystemBLL.Services.Classes
{
    public class StudentServices : IStudentServices
    {

        private readonly IUnitOfWork _uof;

        public StudentServices(IUnitOfWork uof)
        {
            _uof = uof;
        }

        public async Task<List<ExamSummaryDto>> GetPublishedExams()
        {
            var examRepo = _uof.GetEaxmReposatory();
            var exams = await examRepo.GetPublishedExams();

            if (exams.Any())
            {
                return exams.Select(ex => new ExamSummaryDto()
                {
                    id = ex.Id,
                    Title = ex.Title,
                    Description = ex.Description,
                    durationMinutes = ex.DurationInMinutes,
                    passingPercentage = ex.PassingPercentage,
                    questionCount= examRepo.CountQuestions(ex.Id),
                    totalMarks = examRepo.GetExamTotalMarks(ex.Id) ?? throw new InvalidDataException()
                    
                }
                ).ToList();
            }
            else
            {
                return new();
            }


        }

        public async Task<ExamSummaryDto?> GetPublishedExamsById(int examId)
        {
            var examRepo = _uof.GetEaxmReposatory();
            var exam = await examRepo.GetPublishedExambyId(examId);

            if (exam is not null)
            {
                return new ExamSummaryDto()
                {
                    id = exam.Id,
                    Title = exam.Title,
                    Description = exam.Description,
                    durationMinutes = exam.DurationInMinutes,
                    passingPercentage = exam.PassingPercentage,
                    questionCount = examRepo.CountQuestions(exam.Id),
                    totalMarks = examRepo.GetExamTotalMarks(exam.Id) ?? throw new InvalidDataException()
                };
            }
            else
            {
                return null;
            }


        }

        public async Task<AttemptSessionDto> StartAttemptSession(int examId, int StudentId)
        {

            var ExamAttemptRepo = _uof.GetReposatory<ExamAttempt>();
            var ExamRepo = _uof.GetEaxmReposatory();
            var Fullexam = await ExamRepo.GetFullExamById(examId);

            if (Fullexam is null)
            { throw new KeyNotFoundException("Exam doesn't exist"); }

            if (!Fullexam.Questions.Any())
            { throw new InvalidOperationException("Exam have no questions"); }

            if (Fullexam.IsPublished == false)
            { throw new InvalidOperationException("can't start attempt on unpublished exam"); }

            ExamAttempt examAttempt;
            var existing = await ExamAttemptRepo.GetAll(x => x.UserID == StudentId && x.ExamID == examId&& x.Status == "OnGoing");
            if (existing.Any())
            {
                examAttempt = existing.SingleOrDefault()!;

                return new AttemptSessionDto()
                {
                    attemptId = examAttempt.Id,
                    examId = Fullexam.Id,
                    examTitle = Fullexam.Title,
                    durationMinutes = Fullexam.DurationInMinutes,
                    questions = Fullexam.Questions.
                    Select(q => new AttemptQuestionDto()
                    {
                        marks = q.Marks,
                        id = q.Id,
                        questionText = q.QuestionText,
                        choices = q.Choices.
                        Select(ch => new AttemptChoiceDto()
                        {
                            choiceText = ch.ChoiceText,
                            id = ch.Id
                        }).ToList()

                    }).ToList(),
                };

            }

            examAttempt = new ExamAttempt()
            {
                ExamID = Fullexam.Id,
                TotalMarks = _uof.GetEaxmReposatory().GetExamTotalMarks(Fullexam.Id) ?? throw new InvalidDataException("can't calculate TotalMarks"),
                Status = "OnGoing",
                UserID = StudentId,


            };
            ExamAttemptRepo.Add(examAttempt);
            var IsCreated = await _uof.SaveChanges();

            if (IsCreated)
            {
                return new AttemptSessionDto()
                {
                    attemptId = examAttempt.Id,
                    examId = Fullexam.Id,
                    examTitle = Fullexam.Title,
                    durationMinutes = Fullexam.DurationInMinutes,
                    questions = Fullexam.Questions.
                    Select(q => new AttemptQuestionDto()
                    {
                        marks = q.Marks,
                        id = q.Id,
                        questionText = q.QuestionText,
                        choices = q.Choices.
                        Select(ch => new AttemptChoiceDto()
                        {
                            choiceText = ch.ChoiceText,
                            id = ch.Id
                        }).ToList()

                    }).ToList(),
                };

            }
            else
            { throw new InvalidOperationException("can't start the attempt"); }



        }

        public async Task<AttemptResultDto> SubmitAttempt(int attemptId, int userId, List<SavedAnswerDto> userAnswers)
        {
            var attemptRepo = _uof.GetReposatory<ExamAttempt>();
            var answerRepo = _uof.GetReposatory<AttemptAnswer>();

            var attempt = await attemptRepo.GetById(attemptId);
            if (attempt is null)
                throw new KeyNotFoundException("ExamAttempt doesn't exist");

            if (attempt.UserID != userId)
                throw new UnauthorizedAccessException("attempt don't belong to user");

            if (attempt.Status != "OnGoing")
                throw new InvalidOperationException("Attempt already submitted");

            var exam = await _uof.GetEaxmReposatory().GetFullExamById(attempt.ExamID)
                ?? throw new KeyNotFoundException("couldn't find the exam of the attempt");

            if (userAnswers.GroupBy(a => a.questionId).Any(g => g.Count() > 1))
                throw new InvalidOperationException("Duplicate answers for a question");

            var questions = exam.Questions.ToDictionary(q => q.Id);
            decimal score = 0;

            foreach (var ans in userAnswers)
            {
                if (!questions.TryGetValue(ans.questionId, out var question))
                    throw new InvalidOperationException($"Question {ans.questionId} isn't in this exam");

                if (ans.selectedChoiceId is not int choiceId)
                    continue;                                   // unanswered counts as wrong

                var choice = question.Choices.FirstOrDefault(c => c.Id == choiceId)
                    ?? throw new InvalidOperationException($"Choice {choiceId} isn't in question {question.Id}");

                if (choice.IsCorrect) score += question.Marks;

                answerRepo.Add(new AttemptAnswer
                {
                    ExamAttemptId = attempt.Id,
                    QuestionId = question.Id,
                    ChoiceId = choice.Id,
                    IsCorrect = choice.IsCorrect
                });
            }

            attempt.Score = score;
            attempt.Percentage = attempt.TotalMarks > 0 ? score / attempt.TotalMarks * 100 : 0;
            attempt.Status = "Submitted";
            attempt.EndedAt = DateTime.Now;

            if (!await _uof.SaveChanges())
                throw new InvalidOperationException("can't save final result");

            return new AttemptResultDto
            {
                AttemptId = attempt.Id,
                status = DTOs.StudentDtos.enums.studentStatus.Submitted,
                startTime = attempt.StartedAt.ToString(),
                endTime = attempt.EndedAt.ToString(),
                Score = attempt.Score,
                TotalMarks = attempt.TotalMarks,
                Percentage = attempt.Percentage,
                ExamId = attempt.ExamID,
                ExamTitle = exam.Title,
                IsPassed = attempt.Percentage >= exam.PassingPercentage
            };
        }
        public async Task<List<AttemptResultDto>> GetAttempts(int userId)
        {
            var Attempts = await _uof.GetReposatory<ExamAttempt>().GetAll(x => x.UserID == userId);
            List<AttemptResultDto> Results = new List<AttemptResultDto>();
            Exam? exam;
            foreach (var at in Attempts)
            {
                exam = await _uof.GetEaxmReposatory().GetPastPublishedExambyId(at.ExamID);

                Results.Add(new()
                {

                    startTime = at.StartedAt.ToString(),
                    Score = at.Score,
                    status = DTOs.StudentDtos.enums.studentStatus.Submitted,
                    AttemptId = at.Id,
                    endTime = at.EndedAt.ToString(),
                    ExamId = at.ExamID,
                    ExamTitle = exam!.Title ,
                    IsPassed = at.Percentage >= exam.PassingPercentage,
                    Percentage = at.Percentage,
                    TotalMarks = at.TotalMarks
                });
             }

            return Results;



        }




    }

}

