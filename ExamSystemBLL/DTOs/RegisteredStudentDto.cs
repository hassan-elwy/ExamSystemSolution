using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemBLL.DTOs
{
    public class RegisteredStudentDto
    {
        public int id {  get; set; }
        public string firstName {  get; set; }

        public string lastName { get; set; }

        public string email { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
