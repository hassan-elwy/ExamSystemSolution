using ExamSystemBLL.DTOs.StudentDtos;
using ExamSystemBLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace ExamSystemPL.Controllers
{
    [Route("api/attempts")]
    [ApiController]
    public class AttemptController : ApiBaseController
    {
        private readonly IStudentServices _studentServices;

        public AttemptController(IStudentServices studentServices)
        {
            this._studentServices = studentServices;
        }

        [Authorize]
        [HttpPost("start")]

        public async Task<ActionResult<AttemptSessionDto>> StartAttemptSession(StartExamDto startExamDto)//just to obtain id
        {
            int examId = startExamDto.ExamId;
            var currentUser = await GetAuthenticatedUserAsync();
            if (currentUser is null)
            {
                return NotFound("User not found");
            }
            try
            {


                var attemptSession = await _studentServices.StartAttemptSession(examId, currentUser.userId);

                if (attemptSession is not null)
                {
                    return Ok(attemptSession);
                }
                else
                {
                    return BadRequest("Can't get started");
                }

            }catch (Exception ex) {return BadRequest(ex.Message); }
        }

        [Authorize]
        [HttpPost()]
        [Route("{attemptId}/submit")]
        public async Task<ActionResult<AttemptResultDto>> SubmitExam([FromRoute] int attemptId, [FromBody] SubmitAnswersDto UserSubmission)
        {
            var currentUser = await GetAuthenticatedUserAsync();
            if (currentUser is null)
            {
                return NotFound("User not found");
            }

            try
            {
            var ExamResult = await _studentServices.SubmitAttempt(attemptId, currentUser.userId, UserSubmission.answers);
            

            if(ExamResult is not null)
            { return Ok(ExamResult); }
            else
            { return BadRequest("exam Result can't be calculated"); }
            }catch(Exception ex) { return BadRequest(ex.Message); }
        }

        [Authorize]
        [HttpGet("my")]
        public async Task<ActionResult<AttemptResultDto>> MyResults()
        {
            var currentUser = await GetAuthenticatedUserAsync();
            if (currentUser is null)
            {
                return NotFound("User not found");
            }

            try
            {
                var ExamResult = await _studentServices.GetAttempts( currentUser.userId);


                if (ExamResult is not null)
                { return Ok(ExamResult); }
                else
                { return BadRequest("exam Result can't be calculated"); }
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }
    }
}
