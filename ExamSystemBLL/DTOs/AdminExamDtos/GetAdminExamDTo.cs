using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemBLL.DTOs.AdminExamDtos
{
    public class GetAdminExamDTo
    {
        public int id { get; set; }
        public string Title {  get; set; }
        public string? Description { get; set; }

        public int DurationMinutes {  get; set; }

        public decimal passingPercentage { get; set; }

        public bool IsPublished { get; set; }

        public int attemptCount { get; set; }

        public int QuestionCount { get; set; }
    }
}
