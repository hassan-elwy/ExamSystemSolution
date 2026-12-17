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

        public async Task<List<Exam>> GetPublishedExams()
        {
            return await _context.Exams.Where(ex => ex.IsPublished == true).ToListAsync();
        }

       public async Task<List<Exam>> GetExamsByCreatorId(int CreatorId)
        {
            var AdminExamList = await _context.Exams.Where(ex => ex.CreatorID == CreatorId).ToListAsync();
            if(AdminExamList.Any())
            {
                return AdminExamList;
            }
            else
            { return new(); }
        }
        public async Task<List<Exam>> GetFullExam()
        {
            var ExamList = _context.Set<Exam>();        
            if(ExamList != null )
           return await ExamList.Where(Ex=>Ex.Questions.Any()).Include(ex => ex.Questions).ThenInclude(Q => Q.Choices).ToListAsync();
            else
            { return new(); }


        }

     

        public async Task<bool> IsCreatedByUser(int examid,int creatorId)
        {
            var exam =await _context.Exams.FindAsync(examid);

            if(exam is null)
            { return false; }
            
            return exam.CreatorID ==creatorId;

        }
    }
}
