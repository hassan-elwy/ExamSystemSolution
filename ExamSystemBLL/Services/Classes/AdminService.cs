using ExamSystemBLL.DTOs;
using ExamSystemBLL.Services.Interfaces;
using ExamSystemDAL.Models;
using ExamSystemDAL.Reposatory.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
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
   
        public async Task<bool> CreateExam() {  return true; }
    }
}
