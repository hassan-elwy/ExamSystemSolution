using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemBLL.DTOs.StudentDtos
{
    public class SubmitAnswersDto
    {
        public List<SavedAnswerDto> answers { get; set; } = new();
    }
}
