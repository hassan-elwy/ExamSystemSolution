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

        [Authorize(policy: "Adminstration")]
        [HttpGet("exams")]
        public async Task<ActionResult<GetAdminExamDTo>> GetMyExam()
        {
            var CurrentUser = await GetAuthenticatedUserAsync();

            var examList = await _adminService.GetMyAdminExams(CurrentUser.userId);
            foreach (var exam in examList)
            {
                exam.attemptCount = await _adminService.CountExamAttempts(exam.id);
                exam.QuestionCount = (await _adminService.GetExamQuestions(exam.id)).Count();
            }

            if (examList is not null && examList.Any())
            { return Ok(examList); }
            else
            { return BadRequest("No exams exist"); }

        }

        [Authorize(policy: "Adminstration")]
        [HttpGet("dashboard")]
        public async Task<ActionResult<DashBoardDTO>> GetMyStates()
        {
            try
            {

                var CurrentUser = await GetAuthenticatedUserAsync();

                var states = await _adminService.GetAdminStates(CurrentUser.userId);

                if (states is not null)
                { return Ok(states); }
                else
                { return BadRequest("No states exist"); }

            }
            catch (Exception ex) { return BadRequest(ex.Message); }

        }


        [Authorize(policy: "Adminstration")]
        [HttpGet]
        [Route("exams/{examid}/questions")]

        public async Task<ActionResult<GetAdminQuestionDto>> GetExamQuestion(int examId)
        {
            var QuestionList = await _adminService.GetExamQuestions(examId);

            if (QuestionList is not null && QuestionList.Any())
            { return Ok(QuestionList); }
            else
            { return Ok(QuestionList); }//no question exist --wasBA

        }

        [Authorize(policy: "Adminstration")]
        [HttpPost("exams")]

        public async Task<ActionResult<GetAdminExamDTo>> CreateExam(CreatedExamDto createdExamDto)
        {
            AuthenticatedUserDTO? CurrentUser = await GetAuthenticatedUserAsync();
          

            if (CurrentUser is null)
            {
                return NotFound("no creator-currentUser found");
            }
            var ExamResult = await _adminService.CreateExam(createdExamDto, CurrentUser!);

            if (ExamResult is not null)
            { return Ok(ExamResult); }
            else
            { return BadRequest(); }
        }


        [Authorize(policy: "Adminstration")]
        [Authorize]
        [HttpPut("exams/{ExamId}")]

        public async Task<ActionResult<string>> UpdateExam(UpdatedExamDto updatedExamDto, int ExamId)
        {
            var CurrentUser = await GetAuthenticatedUserAsync();

            if (CurrentUser is null)
            { return NotFound("No creator-currentUser found"); }

            var isUdpated = await _adminService.UpdateExam(updatedExamDto, CurrentUser, ExamId);

            if (isUdpated)
            { return Ok(); }
            else
            {
                return BadRequest("Exam not updated");
            }
        }


        [Authorize(policy: "Adminstration")]
        [Authorize]
        [HttpDelete("exams/{ExamId}")]
        public async Task<ActionResult<string>> DeleteExam(int ExamId)
        {
            try
            {


                var CurrentUser = await GetAuthenticatedUserAsync();

                if (CurrentUser is null)
                { return NotFound("No creator-currentUser found"); }

                var IsDeleted = await _adminService.DeleteExam(ExamId, CurrentUser);

                if (IsDeleted)
                { return Ok(); }
                else
                {
                    return BadRequest("Exam not Deleted");
                }

            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        [Authorize(policy: "Adminstration")]
        [HttpPost()]
        [Route("exams/{examid}/questions")]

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


        [Authorize(policy: "Adminstration")]
        [HttpPut()]
        [Route("questions/{questionId}")]
        public async Task<ActionResult<QuestionDto>> UpdateExamQuestion(int questionId, QuestionDto updatedQuestionDto)
        {
            try
            {
                var Currentuser = await GetAuthenticatedUserAsync();
                if (Currentuser is null)
                { return NotFound("user isn't found "); }

                var IsUpdated = await _adminService.UpdateQuestion(questionId, updatedQuestionDto, Currentuser.userId);

                if (IsUpdated)
                {
                    return Ok(IsUpdated);
                }
                else
                {
                    return BadRequest();
                }
            }
            catch (Exception ex) { return BadRequest(ex.Message); }

        }

        [Authorize(policy: "Adminstration")]
        [HttpDelete()]
        [Route("questions/{questionId}")]

        public async Task<ActionResult<bool>> DeleteExamQuestion(int QuestionId)
        {
            try
            {

                var Currentuser = await GetAuthenticatedUserAsync();
                if (Currentuser is null)
                { return NotFound("user isn't found "); }

                var IsDeleted = await _adminService.DeleteQuestion(QuestionId, Currentuser.userId);

                if (IsDeleted)
                { return Ok(IsDeleted); }
                else
                { return BadRequest(IsDeleted); }


            }
            catch (Exception ex) { return BadRequest(ex); }
        }

        [Authorize(policy: "Adminstration")]
        [HttpPatch()]
        [Route("exams/{examid}/publish")]

        public async Task<ActionResult<string>> PublishExam(int examid)
        {
            try
            {
                var Currentuser = await GetAuthenticatedUserAsync();

                if (Currentuser is null)
                { return NotFound("user isn't found "); }

                var IsPublished = await _adminService.ActivateExamPublish(examid, Currentuser.userId);

                if (IsPublished)
                { return Ok(); }
                else
                { return BadRequest("Exam Already Published"); }


            }
            catch (Exception ex) { return BadRequest(ex); }

        }

    }
}
