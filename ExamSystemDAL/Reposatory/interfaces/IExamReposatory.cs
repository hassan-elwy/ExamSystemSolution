using ExamSystemDAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemDAL.Reposatory.interfaces
{
    public interface IExamReposatory:IGenericReposatory<Exam>
    {
        public Task<List<Exam>> GetPublishedExams();
        public Task<List<Exam>> GetExamsByCreatorId(int CreatorId);

        public Task<List<Exam>> GetFullExam();
        public Task<bool> IsCreatedByUser(int examid, int creatorId);

    }
}
