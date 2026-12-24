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
        public  int CountQuestions(int examId)
        {
            return  _context.Questions.Where(q => q.ExamId == examId).Count();
        }
        public async Task<List<Exam>> GetPublishedExams()
        {
            var PublisedExam= await _context.Exams.Where(ex => ex.IsPublished == true).ToListAsync();
            if(PublisedExam.Any())
            { return PublisedExam; }
            else { return new(); }
        }

        public async Task<Exam?> GetPastPublishedExambyId(int examID)
        {
            var PublisedExam = await _context.Exams.Where(ex => ex.IsPublished == true).IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == examID);

            if (PublisedExam is not null)
            { return PublisedExam; }
            else { return null; }
        }
        public async Task<Exam?> GetPublishedExambyId(int examID)
        {
            var PublisedExam = await _context.Exams.Where(ex => ex.IsPublished == true).FirstOrDefaultAsync(x => x.Id == examID);

            if (PublisedExam is not null)
            { return PublisedExam; }
            else { return null; }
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
        public async Task<Exam?> GetFullExamById(int examId)
        {
            var FullExam = await _context.Set<Exam>()
                .Include(ex => ex.Questions)
                .ThenInclude(Q => Q.Choices)
                .FirstOrDefaultAsync(x => x.Id == examId);

            if (FullExam != null)
                return FullExam;
            else
            { return null; }


        }

        public decimal? GetExamTotalMarks(int examId)
        {
            var FullExam = _context.Exams
                .Where(Ex => Ex.Questions.Any())
                .Include(ex => ex.Questions).ToList()
                .FirstOrDefault(ex=>ex.Id==examId);

            if(FullExam is null)
            { return null; }

          decimal total=  FullExam.Questions.Select(q => q.Marks).Sum();

            return total;            
          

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
