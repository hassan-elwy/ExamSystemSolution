using ExamSystemBLL.DTOs.StudentDtos.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemBLL.DTOs.StudentDtos
{
    public class AttemptResultDto
    {
        public int AttemptId { get; set; }
        public int ExamId { get; set; }

        public string ExamTitle { get; set; } = null!;

        public decimal? Score { get; set; }

        public decimal? TotalMarks { get; set; }

        public decimal? Percentage { get; set; }

        public bool? IsPassed { get; set; }

        public studentStatus status { get; set; }

        public string? startTime { get; set; }

        public string? endTime { get; set; } 

    }
}
