using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemBLL.DTOs.AdminExamDtos
{
    public class QuestionDto
    {
        public string questionText { get; set; }
        public decimal marks { get; set; }

        public List<AdminChoiceDto> Choices { get; set; } = new List<AdminChoiceDto>();
    }
}
