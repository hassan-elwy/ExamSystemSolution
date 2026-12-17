using ExamSystemDAL.Models;
using ExamSystemDAL.Models.IdentityModule;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemDAL.Reposatory.interfaces
{
    public interface IUnitOfWork
    {
        public IGenericReposatory<TModel> GetReposatory<TModel>() where TModel : BaseEntity, new();
        public IExamReposatory GetEaxmReposatory();

        public IQuestionReposatory GetQuestionReposatory();

        public Task<bool> SaveChanges();
        public UserManager<Appuser> GetUserManager();


    }
}
