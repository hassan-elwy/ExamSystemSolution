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
        public Task<Exam?> GetPublishedExambyId(int examID);
        public Task<Exam?> GetPastPublishedExambyId(int examID);


        public Task<List<Exam>> GetExamsByCreatorId(int CreatorId);

        public Task<List<Exam>> GetFullExam();
        public Task<Exam?> GetFullExamById(int examId);
        public decimal? GetExamTotalMarks(int examId);
        public int CountQuestions(int examId);


        public Task<bool> IsCreatedByUser(int examid, int creatorId);

    }
}
