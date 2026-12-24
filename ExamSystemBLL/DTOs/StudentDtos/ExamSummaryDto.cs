using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemBLL.DTOs.StudentDtos
{
    public class ExamSummaryDto
    {
        public int id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }

        public int durationMinutes { get; set; }
        public int questionCount { get; set; }

        public decimal passingPercentage { get; set; }

        public decimal totalMarks { get; set; }

        public int? AttemptId { get; set; }

        public bool? AttemptStatus { get; set; }
    }
}
