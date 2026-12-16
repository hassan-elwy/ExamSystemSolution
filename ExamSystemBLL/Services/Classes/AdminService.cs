using Azure.Core;
using ExamSystemBLL.DTOs;
using ExamSystemBLL.DTOs.AdminExamDtos;
using ExamSystemBLL.DTOs.IdentityDtos.UserDtos;
using ExamSystemBLL.Services.Interfaces;
using ExamSystemDAL.Models;
using ExamSystemDAL.Models.IdentityModule;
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

        public async Task<List<RegisteredStudentDto>> GetRegisteredStudents()
        {
            var Users =await _uof.GetReposatory<User>().GetAll();
            Users = Users.Where(x => x.Role == ExamSystemDAL.Models.enums.Roles.User).ToList();
            


            if(Users.Any())
            {
                return Users.Select(U => new RegisteredStudentDto()
                { id = U.Id ,firstName=U.FirstName,lastName=U.LastName,CreatedAt=U.CreatedAt,email=U.Email}
                ).ToList();
            }
            else { return new(); }

        }
   
        public async Task<bool>CreateExam(CreatedExamDto createdExam,AuthenticatedUserDTO CurrentUser) //to be continued (after Authentication)
        {
            
            var isUserValid = await CheckUser(CurrentUser);
          
            if (!isUserValid)
            { return false; }

            Exam exam = new Exam()
            {
                Title = createdExam.Title,
                Description = createdExam.Description,
                DurationInMinutes = createdExam.DurationInMinutes,
                PassingPercentage = createdExam.passingPercentage,
                CreatorID=CurrentUser.userId,
            };

            _uof.GetReposatory<Exam>().Add(exam);
            bool isSaved =  _uof.SaveChanges();

            if (isSaved)
                return true;
            else
            { return false; }
        }
        
        public async Task<bool>AddQuestionToExam()

        public async Task<List<GetAdminExamDTo>> GetAdminExams()//(we get all exams,we will need to specify according to Creator after auth)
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
                return new();
            }
            

        }

        public async Task<List<GetAdminQuestionDto>>GetExamQuestions(int examId)
        {
            var ExamList = await _uof.GetEaxmReposatory().GetFullExam();
            
            if (ExamList is null || !ExamList.Any())
            { return new();}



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
            else { return new(); }
            
        }


        private async Task<bool>CheckUser(AuthenticatedUserDTO curentUser)
        {
            var DomainUser = await _uof.GetReposatory<User>().GetById(curentUser.userId);

            if (DomainUser is null)
                return false;

            return DomainUser.Email.Trim().ToLower()== curentUser.Email.Trim().ToLower();
        }
    
    }
}
