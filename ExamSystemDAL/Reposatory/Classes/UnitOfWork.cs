using ExamSystemDAL.Data.Contexts;
using ExamSystemDAL.Models;
using ExamSystemDAL.Models.IdentityModule;
using ExamSystemDAL.Reposatory.interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemDAL.Reposatory.Classes
{
    public class UnitOfWork:IUnitOfWork
    {
        private Dictionary<Type,Object> RepoDictinoary=new Dictionary<Type,Object>();
        private readonly ExamDbContext _context;
        private readonly UserManager<Appuser> _userManager;

        public UnitOfWork(ExamDbContext context,UserManager<Appuser> userManager)
        { 
          _context= context;
          _userManager = userManager;
        }

        public IGenericReposatory<TModel> GetReposatory<TModel>() where TModel:BaseEntity,new()
        {
            if(RepoDictinoary.TryGetValue(typeof(TModel),out var EntityRepo))
            {
                return (IGenericReposatory<TModel>) EntityRepo;
            }
            else
            {
                var NewRepo = new GenericReposatory<TModel>(_context);
                RepoDictinoary.Add(typeof(TModel),NewRepo  );
                return NewRepo;

            }
        }

        public UserManager<Appuser> GetUserManager()
        {
            return _userManager;
        }

        public IExamReposatory GetEaxmReposatory()
        {
            
                var NewRepo = new ExamReposatory(_context);
                return NewRepo; 
            
        }
        public IQuestionReposatory GetQuestionReposatory()
        {

            var NewRepo = new QuestionReposatory(_context);
            return NewRepo;

        }

        public async Task<bool> SaveChanges()
        {
            return await _context.SaveChangesAsync()>0;
        }

        
    }
}
