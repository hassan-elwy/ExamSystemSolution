using ExamSystemDAL.Data.Contexts;
using ExamSystemDAL.Models;
using ExamSystemDAL.Reposatory.interfaces;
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

        public UnitOfWork(ExamDbContext context)
        { _context= context; }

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

        public IExamReposatory GetEaxmReposatory()
        {
            
                var NewRepo = new ExamReposatory(_context);
                return NewRepo; 
            
        }

        public bool SaveChanges()
        {
            return _context.SaveChanges()>0;
        }

        
    }
}
