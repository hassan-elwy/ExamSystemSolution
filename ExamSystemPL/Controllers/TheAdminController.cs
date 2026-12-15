using ExamSystemBLL.DTOs;
using ExamSystemBLL.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExamSystemPL.Controllers
{
    [Route("api/admin")]
    [ApiController]
    public class TheAdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public TheAdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpGet]
        [Route("students")]
        public async Task<ActionResult<RegisteredStudentDto>> GetRegisteredStudents()
        {
            var Students = await _adminService.GetRegisteredStudents();
            if(Students is not null&&Students.Any())
            return  Ok(Students );
            else
            {
                return BadRequest("No Student Exist");
            }
        }
        [HttpGet]
        [Route("exams")]
        public async Task<ActionResult<GetAdminExamDTo>> GetExam()
        {
            var examList = await _adminService.GetAdminExams();

            if(examList is not null&& examList.Any())
            { return Ok(examList); }
            else
            { return BadRequest("No exams exist"); }
                
        }

        [HttpGet]
        [Route("questions")]

        public async Task<ActionResult<GetAdminQuestionDto>> GetExamQuestion( int examId)
        {
            var QuestionList=await _adminService.GetExamQuestions(examId);

            if (QuestionList is not null && QuestionList.Any())
            { return Ok(QuestionList); }
            else
            { return BadRequest("No question exist"); }

        }
    }
}
