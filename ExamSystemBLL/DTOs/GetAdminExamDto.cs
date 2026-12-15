using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemBLL.DTOs
{
    public class GetAdminExamDTo
    {
        public int id;
        public string Title = null!;
        public string? Description;

        public int DurationInMinutes;

        public decimal passingPercentage;
    }
}
