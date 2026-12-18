using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemBLL.DTOs.StudentDtos
{
    public class SavedAnswerDto
    {
        public int questionId { get; set; }
        public int? SelectedChoiceId { get; set; }
    }
}
