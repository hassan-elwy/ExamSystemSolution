using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemBLL.DTOs.AdminExamDtos
{
    public class GetAdminChoiceDto
    {

        public int id;
        public string ChoiceText { get; set; } = null!;
        public bool IsCorrect { get; set; }

    }
}
