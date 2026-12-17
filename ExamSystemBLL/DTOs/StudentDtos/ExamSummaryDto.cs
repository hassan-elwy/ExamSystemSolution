using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemBLL.DTOs.StudentDtos
{
    public class ExamSummaryDto
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }

        public int DurationInMinutes { get; set; }

        public decimal passingPercentage { get; set; }

        public decimal Total { get; set; }


    }
}
