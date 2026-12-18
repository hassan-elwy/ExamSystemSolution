using ExamSystemBLL.DTOs.AdminExamDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemBLL.DTOs.StudentDtos
{
    public class AttemptQuestionDto
    {
        public int QuestionId { get; set; }

        public string questionText { get; set; } = null!;
        public decimal marks { get; set; }

        public List<AttemptChoiceDto> Choices { get; set; } = new List<AttemptChoiceDto>();

    }
}
