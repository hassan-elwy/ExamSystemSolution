using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemBLL.DTOs.AdminExamDtos
{
    public class CreatedExamDto//to be continued (after Authentication)
    {
        public string Title { get; set; } = null!;
       public string? Description { get; set; }

        public int DurationInMinutes { get; set; }

        public decimal passingPercentage { get; set; }
    }
}
