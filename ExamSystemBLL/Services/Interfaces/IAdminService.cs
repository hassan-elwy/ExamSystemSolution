using ExamSystemBLL.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemBLL.Services.Interfaces
{
    public interface IAdminService
    {
        public Task<List<RegisteredStudentDto>?> GetRegisteredStudents();

    }
}
