using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemBLL.DTOs.StudentDtos
{
    public class AttemptChoiceDto
    {

        public int id { get; set; }
        public string choiceText { get; set; } = null!;
    }
}
