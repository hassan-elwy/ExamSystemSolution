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
    public class QuestionReposatory : GenericReposatory<Question>, IQuestionReposatory
    {
        
        private readonly ExamDbContext _context;


        public QuestionReposatory(ExamDbContext dbContext) : base(dbContext)
        {

            _context = dbContext;

        }

        public async Task<Question?> GetFullQuestionById(int QuestionId)
        {
            var QuestionAndChoices = await _context.Questions.Include(q => q.Choices).FirstOrDefaultAsync(QAC => QAC.Id == QuestionId);
            
            if (QuestionAndChoices != null)
                return QuestionAndChoices;
            else
            { return null; }


        }

        public async Task<bool> IsCreatedByUser(int QuestionId,int CreatorId)
        {
            var QuestionAndExam = await _context.Questions.Include(q => q.ExamId).FirstOrDefaultAsync(x => x.Id == QuestionId);

            if(QuestionAndExam is null)
            { return false; }
            else
            return QuestionAndExam.Exam.CreatorID==CreatorId;


          
        }
        public async Task<List<Choice> >GetChoicesByQuestionId(int QuestionID)
        {
            var Choices=await _context.Choices.Where(ch=>ch.QuestionId==QuestionID).ToListAsync();

            if(Choices.Any())
                return Choices;
            else
            { return new(); }
        }

        

    }
}
