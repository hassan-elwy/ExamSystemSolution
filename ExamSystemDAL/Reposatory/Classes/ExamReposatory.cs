using ExamSystemDAL.Data.Contexts;
using ExamSystemDAL.Models;
using ExamSystemDAL.Reposatory.interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemDAL.Reposatory.Classes
{
    public class ExamReposatory:GenericReposatory<Exam>,IExamReposatory
    {

        private readonly ExamDbContext _context;


        public ExamReposatory(ExamDbContext dbContext):base(dbContext)
        {

            _context = dbContext;
            
        }


        public async Task<List<Exam>> GetFullExam()
        {
            var ExamList = _context.Set<Exam>();        
            if(ExamList != null )
           return await ExamList.Where(Ex=>Ex.Questions.Any()).Include(ex => ex.Questions).ThenInclude(Q => Q.Choices).ToListAsync();
            else
            { return new(); }


        }

    }
}
