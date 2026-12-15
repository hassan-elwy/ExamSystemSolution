using ExamSystemBLL.DTOs;
using ExamSystemBLL.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExamSystemPL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TheAdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public TheAdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpGet]
        public async Task<ActionResult<RegisteredStudentDto>> GetRegisteredStudents()
        {
            var Students = await _adminService.GetRegisteredStudents();
            if(Students is not null||Students.Any())
            return  Ok(Students );
            else
            {
                return BadRequest("No Student Exist");
            }
        }
    }
}
