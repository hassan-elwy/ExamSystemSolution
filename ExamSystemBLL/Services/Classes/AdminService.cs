using ExamSystemBLL.DTOs;
using ExamSystemBLL.Services.Interfaces;
using ExamSystemDAL.Models;
using ExamSystemDAL.Reposatory.Classes;
using ExamSystemDAL.Reposatory.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemBLL.Services.Classes
{
    public class AdminService:IAdminService
    {
        private readonly IUnitOfWork _uof;

        public AdminService(IUnitOfWork uof)
        {
            _uof = uof;
        }

        public async Task<List<RegisteredStudentDto>?> GetRegisteredStudents()
        {
            var Users =await _uof.GetReposatory<User>().GetAll();
            Users = Users.Where(x => x.Role == ExamSystemDAL.Models.enums.Roles.User).ToList();
            


            if(Users.Any())
            {
                return Users.Select(U => new RegisteredStudentDto()
                { id = U.Id ,firstName=U.FirstName,lastName=U.LastName,CreatedAt=U.CreatedAt,email=U.Email}
                ).ToList();
            }
            else { return null; }

        }
   
        public async Task<bool> CreateExam(CreatedExamDto createdExam) //to be continued (after Authentication)
        {
            var repo=await _uof.GetReposatory<Exam>().GetAll(); 
            
            
           
            return true; 
        }
   
        public async Task<List<GetAdminExamDTo>?> GetAdminExams()//(we get all exams,we will need to specify according to Creator after auth)
        {   
            var exams=await _uof.GetReposatory<Exam>().GetAll();
           
            if(exams.Any())
            {
                return exams.Select(ex=>new GetAdminExamDTo()
                {id=ex.Id,Title=ex.Title,Description=ex.Description,DurationInMinutes=ex.DurationInMinutes,passingPercentage=ex.PassingPercentage }
                ).ToList();
            }
            else
            {
                return null;
            }
            

        }

        public async Task<List<GetAdminQuestionDto>?>GetExamQuestions(int examId)
        {
            var ExamList = await _uof.GetEaxmReposatory().GetFullExam();
            
            if (ExamList is null || !ExamList.Any())
            { return null;}



            var ExamQuestions = ExamList.FirstOrDefault(el => el.Id == examId)?.Questions;

            
            if(ExamQuestions is not null && ExamQuestions.Any())
            {
                return ExamQuestions.Select(exq => new GetAdminQuestionDto()
                {
                    ExamId = examId,
                    id = exq.Id,
                    QuestionText = exq.QuestionText,
                    Marks = exq.Marks,
                    DisplayOrder = exq.DisplayOrder,
                    Choices = exq.Choices.Select(ch => new GetAdminChoiceDto()
                    {id=ch.Id,ChoiceText=ch.ChoiceText,IsCorrect=ch.IsCorrect }).ToList()

                }).ToList();
            }
            else { return null; }
            
        }
    
    }
}
