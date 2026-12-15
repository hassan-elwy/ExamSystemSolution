using ExamSystemDAL.Data.Contexts;
using ExamSystemDAL.Models;
using ExamSystemDAL.Reposatory.interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemDAL.Reposatory.Classes
{
    public class GenericReposatory<TModel>:IGenericReposatory<TModel> where TModel:BaseEntity,new()
    {
        private readonly ExamDbContext _context;
        

        public GenericReposatory(ExamDbContext dbContext)
        {
            _context = dbContext;
           
        }

        public async Task<List<TModel> > GetAll (Expression<Func<TModel,bool>>? Condition=null)
        {
            if(Condition == null)
            return await _context.Set<TModel>().ToListAsync();
            else
            return await _context.Set<TModel>().Where(Condition).ToListAsync();

               
        }

        public async Task<TModel?> GetById(int id)
        {
            return await _context.Set<TModel>().FindAsync(id);
        }
        public void Add(TModel AddedModel)
        {
            _context.Set<TModel>().Add(AddedModel);

        }
        public void Update(TModel UpdatedModel)
        {
             _context.Set<TModel>().Update(UpdatedModel);
        }

        public void Delete(TModel DeletedModel)
        {
            _context.Set<TModel>().Remove(DeletedModel);
        }



    }
}
