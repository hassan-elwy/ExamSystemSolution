using ExamSystemBLL.DTOs.StudentDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemBLL.Services.Interfaces
{
    public interface IStudentServices
    {
        public Task<List<ExamSummaryDto>> GetPublishedExams();
        public Task<ExamSummaryDto?> GetPublishedExamsById(int examId);
        public Task<AttemptSessionDto> StartAttemptSession(int examId, int StudentId);
        public Task<AttemptResultDto> SubmitAttempt(int attemptId, int userId, List<SavedAnswerDto> userAnswers);
        public Task<List<AttemptResultDto>> GetAttempts(int userId);


    }
}
