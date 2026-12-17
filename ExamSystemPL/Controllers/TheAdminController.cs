using ExamSystemBLL.DTOs;
using ExamSystemBLL.DTOs.AdminExamDtos;
using ExamSystemBLL.DTOs.IdentityDtos.UserDtos;
using ExamSystemBLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExamSystemPL.Controllers
{
    [Route("api/admin")]
    [ApiController]
    public class TheAdminController : ApiBaseController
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
            if (Students is not null && Students.Any())
                return Ok(Students);
            else
            {
                return BadRequest("No Student Exist");
            }
        }
        [HttpGet]
        [Route("GetExams")]
        public async Task<ActionResult<GetAdminExamDTo>> GetExam()
        {
            var examList = await _adminService.GetAdminExams();

            if (examList is not null && examList.Any())
            { return Ok(examList); }
            else
            { return BadRequest("No exams exist"); }

        }

        [Authorize]
        [HttpGet]
        [Route("GetMyExams")]
        public async Task<ActionResult<GetAdminExamDTo>> GetMyExam()
        {
            var CurrentUser = await GetAuthenticatedUserAsync();

            var examList = await _adminService.GetMyAdminExams(CurrentUser.userId);

            if (examList is not null && examList.Any())
            { return Ok(examList); }
            else
            { return BadRequest("No exams exist"); }

        }

        [HttpGet]
        [Route("questions")]

        public async Task<ActionResult<GetAdminQuestionDto>> GetExamQuestion(int examId)
        {
            var QuestionList = await _adminService.GetExamQuestions(examId);

            if (QuestionList is not null && QuestionList.Any())
            { return Ok(QuestionList); }
            else
            { return BadRequest("No question exist"); }

        }

        [Authorize]
        [HttpPost("CreateExam")]

        public async Task<ActionResult<String>> CreateExam(CreatedExamDto createdExamDto)
        {
            AuthenticatedUserDTO? CurrentUser = await GetAuthenticatedUserAsync();

            if (CurrentUser is null)
            {
                return NotFound("no creator-currentUser found");
            }
            var isCreated = await _adminService.CreateExam(createdExamDto, CurrentUser!);

            if (isCreated)
            { return Ok("Exam Created"); }
            else
            { return BadRequest("Exam Not Created"); }
        }

        [Authorize]
        [HttpPut("UpdateExam")]

        public async Task<ActionResult<string>> UpdateExam(UpdatedExamDto updatedExamDto, int ExamId)
        {
            var CurrentUser = await GetAuthenticatedUserAsync();

            if (CurrentUser is null)
            { return NotFound("No creator-currentUser found"); }

            var isUdpated = await _adminService.UpdateExam(updatedExamDto, CurrentUser, ExamId);

            if (isUdpated)
            { return Ok("Exam Updated"); }
            else
            {
                return BadRequest("Exam not created");
            }
        }

        [Authorize]
        [HttpPost("CreateQuestion")]

        public async Task<ActionResult<GetAdminQuestionDto>> CreateExamQuestion(int examId, QuestionDto createdQuestionDto)
        {
            try
            {
                var Currentuser = await GetAuthenticatedUserAsync();
                if (Currentuser is null)
                { return NotFound("user isn't found "); }

                var IsCreated = await _adminService.AddQuestionToExam(examId, createdQuestionDto, Currentuser.userId);

                if (IsCreated is not null)
                {
                    return Ok(IsCreated);
                }
                else
                {
                    return BadRequest();
                }
            }
            catch (Exception ex) { return BadRequest(ex.Message); }

        }


        [Authorize]
        [HttpPut("UpdateQuestion")]
        public async Task<ActionResult<QuestionDto>> UpdateExamQuestion(int questionId, QuestionDto updatedQuestionDto)
        {
            try
            {
                var Currentuser = await GetAuthenticatedUserAsync();
                if (Currentuser is null)
                { return NotFound("user isn't found "); }

                var IsCreated = await _adminService.UpdateQuestion(questionId, updatedQuestionDto);

                if (IsCreated)
                {
                    return Ok(IsCreated);
                }
                else
                {
                    return BadRequest();
                }
            }
            catch (Exception ex) { return BadRequest(ex.Message); }

        }
    }
}
