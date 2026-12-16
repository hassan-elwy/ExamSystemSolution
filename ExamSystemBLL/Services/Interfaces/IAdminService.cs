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
        public Task<List<GetAdminQuestionDto>> GetExamQuestions(int examId);

        public Task<bool> CreateExam(CreatedExamDto createdExam, AuthenticatedUserDTO CurrentUser); //to be continued (after Authentication)

    }
}
