using ExamSystemBLL.DTOs.AdminExamDtos;
using ExamSystemDAL.Models;
using ExamSystemDAL.Reposatory.interfaces;

namespace ExamSystemBLL.Services.Classes
{
    public class StudentServices
    {
        
        private readonly IUnitOfWork _uof;

        public StudentServices(IUnitOfWork uof)
        {
            _uof = uof;
        }

        public async Task<List<GetAdminExamDTo>> GetPublishedExams()
        {

            var exams = await _uof.GetEaxmReposatory().GetPublishedExams();

            if (exams.Any())
            {
                return exams.Select(ex => new GetAdminExamDTo()
                { id = ex.Id, Title = ex.Title, Description = ex.Description, DurationInMinutes = ex.DurationInMinutes, passingPercentage = ex.PassingPercentage }
                ).ToList();
            }
            else
            {
                return new();
            }


        }

    }

}

