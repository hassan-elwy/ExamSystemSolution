using ExamSystemBLL.DTOs;
using ExamSystemBLL.DTOs.AdminExamDtos;
using ExamSystemBLL.DTOs.IdentityDtos.UserDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemBLL.Services.Interfaces
{
    public interface IAdminService
    {
        public Task<List<RegisteredStudentDto>> GetRegisteredStudents();
        public Task<List<GetAdminExamDTo>> GetAdminExams();//(we get all exams,we will need to specify according to Creator after auth)
        public Task<List<GetAdminExamDTo>> GetMyAdminExams(int CreatorId);//(we get all exams,we will need to specify according to Creator after auth)

        public Task<DashBoardDTO> GetAdminStates(int CreatorId);

        public Task<List<GetAdminQuestionDto>> GetExamQuestions(int examId);

        public Task<GetAdminExamDTo?> CreateExam(CreatedExamDto createdExam, AuthenticatedUserDTO CurrentUser); //to be continued (after Authentication) //to be continued (after Authentication) -> fixed
        public Task<bool> UpdateExam(UpdatedExamDto updateExam, AuthenticatedUserDTO CurrentUser, int examId);

        public Task<bool> DeleteExam(int examId, AuthenticatedUserDTO CurrentUser);
        public Task<int> CountExamAttempts(int examId);
        public Task<int> CountTotalAttempts(int CreatorId);

        public Task<GetAdminQuestionDto?> AddQuestionToExam(int ExamId, QuestionDto CreatedQuestion, int CreatorId);
        public Task<bool> UpdateQuestion(int questionId, QuestionDto UpdatedQuestion, int CreatorId);
        public Task<bool> DeleteQuestion(int questionId, int CreatorId);


        public Task<bool> ActivateExamPublish(int examId, int creatorId);



    }
}
