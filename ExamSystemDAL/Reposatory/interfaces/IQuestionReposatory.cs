using ExamSystemDAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemDAL.Reposatory.interfaces
{
    public interface IQuestionReposatory: IGenericReposatory<Question>
    {
        public Task<Question?> GetFullQuestionById(int QuestionId);
        public Task<List<Choice>> GetChoicesByQuestionId(int QuestionID);
        public Task<bool> IsCreatedByUser(int QuestionId, int CreatorId);


    }
}
