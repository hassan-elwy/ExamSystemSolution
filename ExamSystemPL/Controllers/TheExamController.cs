using ExamSystemBLL.DTOs.StudentDtos;
using ExamSystemBLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ExamSystemPL.Controllers
{
    [Route("api/exams")]
    [ApiController]
    public class TheExamController : ApiBaseController
    {
        private readonly IStudentServices _studentServices;

        public TheExamController(IStudentServices studentServices)
        {
            this._studentServices = studentServices;
        }

        [HttpGet()]
        public async Task<ActionResult<ExamSummaryDto>> GetExamSummaries()
        {
            try
            {

                var ExamList = await _studentServices.GetPublishedExams();

                if (ExamList is not null)
                {
                    return Ok(ExamList);
                }
                else
                {
                    return BadRequest();
                }
            }
            catch (Exception ex) { return BadRequest(ex); }


        }

        [HttpGet("{examId}")]
        
        public async Task<ActionResult<ExamSummaryDto>> GetExamSummary(int examId)
        {

            try
            {
                var exam =await _studentServices.GetPublishedExamsById(examId);

                if (exam is not null)
                {
                    return Ok(exam);
                }
                else
                {
                    return NotFound("exam is not found");
                }
            }
            catch (Exception ex) { return BadRequest(ex); }

        }


    }
}
