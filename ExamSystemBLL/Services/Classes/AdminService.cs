using ExamSystemBLL.DTOs;
using ExamSystemBLL.DTOs.AdminExamDtos;
using ExamSystemBLL.DTOs.IdentityDtos.UserDtos;
using ExamSystemBLL.Services.Interfaces;
using ExamSystemDAL.Models;
using ExamSystemDAL.Reposatory.interfaces;

namespace ExamSystemBLL.Services.Classes
{
    public class AdminService : IAdminService
    {
        private readonly IUnitOfWork _uof;

        public AdminService(IUnitOfWork uof)
        {
            _uof = uof;
        }

        public async Task<List<RegisteredStudentDto>> GetRegisteredStudents()
        {
            var Users = await _uof.GetReposatory<User>().GetAll();
            Users = Users.Where(x => x.Role == ExamSystemDAL.Models.enums.Roles.User&& x.Id!=8).ToList();



            if (Users.Any())
            {
                return Users.Select(U => new RegisteredStudentDto()
                { id = U.Id, firstName = U.FirstName, lastName = U.LastName, CreatedAt = U.CreatedAt, email = U.Email }
                ).ToList();
            }
            else { return new(); }

        }

        public async Task<List<GetAdminExamDTo>> GetAdminExams()//(we get all exams,we will need to specify according to Creator after auth)
        {

            var exams = await _uof.GetReposatory<Exam>().GetAll();

            if (exams.Any())
            {
                return exams.Select(ex => new GetAdminExamDTo()
                { id = ex.Id, Title = ex.Title, Description = ex.Description, DurationMinutes = ex.DurationInMinutes, passingPercentage = ex.PassingPercentage, IsPublished = ex.IsPublished }
                ).ToList();
            }
            else
            {
                return new();
            }


        }
        public async Task<List<GetAdminExamDTo>> GetMyAdminExams(int CreatorId)
        {

            var exams = await _uof.GetEaxmReposatory().GetExamsByCreatorId(CreatorId);

            if (exams.Any())
            {
                return exams.Select(ex => new GetAdminExamDTo()
                { id = ex.Id, Title = ex.Title, Description = ex.Description, DurationMinutes = ex.DurationInMinutes, passingPercentage = ex.PassingPercentage, IsPublished = ex.IsPublished }
                ).ToList();
            }
            else
            {
                return new();
            }


        }

        public async Task<DashBoardDTO> GetAdminStates(int CreatorId)
        {
            var Students = await GetRegisteredStudents();
            var myexams = await GetMyAdminExams(CreatorId);
            var Attempts = await CountTotalAttempts(CreatorId); 

            return new DashBoardDTO()
            {
                studentCount = Students.Count()
            ,
                examCount = myexams.Count(),
                attemptCount = Attempts            };

        }

        public async Task<List<GetAdminQuestionDto>> GetExamQuestions(int examId)
        {
            var ExamList = await _uof.GetEaxmReposatory().GetFullExam();

            if (ExamList is null || !ExamList.Any())
            { return new(); }



            var ExamQuestions = ExamList.FirstOrDefault(el => el.Id == examId)?.Questions;


            if (ExamQuestions is not null && ExamQuestions.Any())
            {
                return ExamQuestions.Select(exq => new GetAdminQuestionDto()
                {
                    ExamId = examId,
                    id = exq.Id,
                    QuestionText = exq.QuestionText,
                    Marks = exq.Marks,
                    DisplayOrder = exq.DisplayOrder,
                    Choices = exq.Choices.Select(ch => new AdminChoiceDto()
                    { id = ch.Id, ChoiceText = ch.ChoiceText, IsCorrect = ch.IsCorrect }).ToList()


                }).ToList();
            }
            else { return new(); }

        }


        public async Task<GetAdminExamDTo?> CreateExam(CreatedExamDto createdExam, AuthenticatedUserDTO CurrentUser) //to be continued (after Authentication)
        {

            var isUserValid = await CheckUser(CurrentUser);

            if (!isUserValid)
            { return null; }

            Exam exam = new Exam()
            {
                Title = createdExam.Title,
                Description = createdExam.Description,
                DurationInMinutes = createdExam.durationMinutes,
                PassingPercentage = createdExam.passingPercentage,
                CreatorID = CurrentUser.userId,

            };

            _uof.GetReposatory<Exam>().Add(exam);
            bool isSaved = await _uof.SaveChanges();

            if (isSaved)
                return new GetAdminExamDTo()
                {
                    id = exam.Id,
                    Description = exam.Description,
                    DurationMinutes = exam.DurationInMinutes,
                    passingPercentage = exam.PassingPercentage,
                    Title = exam.Title,
                    IsPublished = exam.IsPublished,
                };
            else
            { return null; }
        }
        public async Task<bool> UpdateExam(UpdatedExamDto updateExam, AuthenticatedUserDTO CurrentUser, int examId) //to be continued (after Authentication)
        {
            var isUserValid = await CheckUser(CurrentUser);

            if (!isUserValid)
            { throw new KeyNotFoundException("conflict between identity and domain user"); }

            var examRepo = _uof.GetEaxmReposatory();
            bool CheckUserOwnership = await examRepo.IsCreatedByUser(examId, CurrentUser.userId);

            if (CheckUserOwnership == false)
            {
                throw new UnauthorizedAccessException("Exam doesn't belong to User");
            }

            var Exam = await examRepo.GetById(examId);

            if (Exam is null)
            { return false; }

            Exam.Title = updateExam.Title ?? Exam.Title;
            Exam.Description = updateExam.Description ?? Exam.Description;
            Exam.PassingPercentage = updateExam.passingPercentage > 0 ? updateExam.passingPercentage : Exam.PassingPercentage;
            Exam.DurationInMinutes = updateExam.DurationInMinutes > 0 ? updateExam.DurationInMinutes : Exam.DurationInMinutes;



            bool isSaved = await _uof.SaveChanges();

            if (isSaved)
                return true;
            else
            { return false; }
        }

        public async Task<bool> DeleteExam(int examId, AuthenticatedUserDTO CurrentUser)
        {

            var ExamRepo = _uof.GetEaxmReposatory();
            var FullExam = await ExamRepo.GetFullExamById(examId);


            if (FullExam is null)
            { throw new KeyNotFoundException("no exam was found"); }

            bool CheckUserOwnership = await ExamRepo.IsCreatedByUser(examId, CurrentUser.userId);
            if (CheckUserOwnership == false)
            {
                throw new UnauthorizedAccessException("Exam doesn't belong to User");
            }


            if (FullExam.IsPublished == false)
            {
                ExamRepo.Delete(FullExam);
                return await _uof.SaveChanges();
            }
            else if (FullExam.IsDeleted)
            {
                return true;
            }
            else
            {
                FullExam.IsDeleted = true;
                return await _uof.SaveChanges();
            }
        }

        public async Task<int> CountExamAttempts(int examId)
        {
            var AttemptRepo = _uof.GetReposatory<ExamAttempt>();

            var Attempts = await AttemptRepo.GetAll(x => x.ExamID == examId);

            return Attempts.Count();


        }

        public async Task<int> CountTotalAttempts(int CreatorId)
        {
            var Exams = await _uof.GetEaxmReposatory().GetExamsByCreatorId(CreatorId);
            var attemptRepo =_uof.GetReposatory<ExamAttempt>();
            int Counter = 0;
            foreach (var ex in Exams)
            {
                Counter += (await attemptRepo.GetAll(x => x.ExamID == ex.Id)).Count();
            }
            //var Attetmpts = await attemptRepo.GetAll(); 
            return Counter;
        }

        public async Task<GetAdminQuestionDto?> AddQuestionToExam(int ExamId, QuestionDto CreatedQuestion, int CreatorId)
        {
            var ExamRepo = _uof.GetEaxmReposatory();
            bool CheckUserOwnership = await ExamRepo.IsCreatedByUser(ExamId, CreatorId);
            if (CheckUserOwnership == false)
            {
                throw new UnauthorizedAccessException("Exam doesn't belong to User");
               
            }
            //var exam = await ExamRepo.GetById(ExamId);
            //if(exam.IsPublished)
            //{ throw new InvalidOperationException("you can't add question for published exam "); }



            Question question = new Question()
            {
                ExamId = ExamId,
                Marks = CreatedQuestion.marks,
                QuestionText = CreatedQuestion.questionText,
                Choices = CreatedQuestion.Choices.Select(ch => new Choice()
                { ChoiceText = ch.ChoiceText, IsCorrect = ch.IsCorrect }).ToList()
            };

            var Repo = _uof.GetReposatory<Question>();

            Repo.Add(question);
            var IsCreated = await _uof.SaveChanges();


            if (IsCreated)
            {
                GetAdminQuestionDto Result = new GetAdminQuestionDto()
                {
                    id = question.Id,
                    Marks = CreatedQuestion.marks,
                    QuestionText = CreatedQuestion.questionText,
                    ExamId = question.ExamId,
                    Choices = question.Choices.Select(ch => new AdminChoiceDto()
                    { id = ch.Id, ChoiceText = ch.ChoiceText, IsCorrect = ch.IsCorrect }).ToList()
                };

                return Result;
            }
            else
            {
                return null;
            }



        }
        public async Task<bool> UpdateQuestion(int questionId, QuestionDto UpdatedQuestion, int CreatorId)//-->To be continued after
        {

            var QuestionRepo = _uof.GetQuestionReposatory();
            bool CheckUserOwnership = await QuestionRepo.IsCreatedByUser(questionId, CreatorId);

            if (CheckUserOwnership == false)
            {
                throw new UnauthorizedAccessException("Exam doesn't belong to User");

            }
           


            var Question = await QuestionRepo.GetById(questionId);

            var TrackedChoices = await QuestionRepo.GetChoicesByQuestionId(questionId);
            try
            {


                if (Question == null)
                { throw new KeyNotFoundException(); }

                //var exam = await _uof.GetEaxmReposatory().GetById(Question.ExamId);
                //if (exam.IsPublished)
                //{ throw new InvalidOperationException("you can't add question for published exam "); }

                Question.QuestionText = UpdatedQuestion.questionText;
                Question.Marks = UpdatedQuestion.marks;

                #region Choice CRUDs
                foreach (var Oldchoice in TrackedChoices)
                {
                    if (UpdatedQuestion.Choices.Select(ch => ch.id).Contains(Oldchoice.Id))
                    {

                        var tempChoice = UpdatedQuestion.Choices.Find(x => x.id == Oldchoice.Id);
                        Oldchoice.IsCorrect = tempChoice.IsCorrect;
                        Oldchoice.ChoiceText = tempChoice.ChoiceText;

                    }
                    else
                    {
                        _uof.GetReposatory<Choice>().Delete(Oldchoice);
                    }
                }

                foreach (var UpdatedChoice in UpdatedQuestion.Choices)
                {
                    if (!TrackedChoices.Select(ch => ch.Id).Contains(UpdatedChoice.id))
                    {
                        _uof.GetReposatory<Choice>().Add(new Choice()
                        {
                            ChoiceText = UpdatedChoice.ChoiceText,
                            IsCorrect = UpdatedChoice.IsCorrect,
                            QuestionId = questionId
                        }

                        );
                    }
                }
                #endregion


                bool IsCreated = await _uof.SaveChanges();


                if (IsCreated)
                {
                    return true;

                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex) { throw ex; }

        }


        public async Task<bool> DeleteQuestion(int questionId, int CreatorId)
        {
            var QuestionRepo = _uof.GetQuestionReposatory();

            bool CheckUserOwnership = await QuestionRepo.IsCreatedByUser(questionId, CreatorId);

            if (CheckUserOwnership == false)
            {
                throw new UnauthorizedAccessException("Exam doesn't belong to User");

            }

            var Question = await QuestionRepo.GetById(questionId);
            var TrackedChoices = await QuestionRepo.GetChoicesByQuestionId(questionId);

            if (Question is null)
            { throw new KeyNotFoundException(); }

            //var exam = await _uof.GetEaxmReposatory().GetById(Question.ExamId);
            //if (exam.IsPublished)
            //{ throw new InvalidOperationException("you can't add question for published exam "); }

            if (TrackedChoices.Any())
            {
                foreach (var ch in TrackedChoices)
                {
                    _uof.GetReposatory<Choice>().Delete(ch);
                }
            }

            QuestionRepo.Delete(Question);

            var IsDeleted = await _uof.SaveChanges();

            if (IsDeleted)
            { return true; }
            else
            { return false; }

        }

        public async Task<bool> ActivateExamPublish(int examId, int creatorId)
        {
            var ExamRepo = _uof.GetEaxmReposatory();
            var exam = await ExamRepo.GetById(examId);

            if (exam is null)
            { throw new KeyNotFoundException("Exam doesn't exist"); }
            bool CheckUserOwnership = await ExamRepo.IsCreatedByUser(examId, creatorId);

            if (CheckUserOwnership == false)
            {
                throw new UnauthorizedAccessException("Exam doesn't belong to User");
            }
            if (exam.IsPublished == false)
            {

                exam.IsPublished = true;
                return await _uof.SaveChanges();
            }
            else
            {
                return false;
            }
        }



        //check is DomainUser same as IdentityUser .. could be removed
        private async Task<bool> CheckUser(AuthenticatedUserDTO curentUser)
        {
            var DomainUser = await _uof.GetReposatory<User>().GetById(curentUser.userId);

            if (DomainUser is null)
                return false;

            return DomainUser.Email.Trim().ToLower() == curentUser.Email.Trim().ToLower();
        }

    }
}
