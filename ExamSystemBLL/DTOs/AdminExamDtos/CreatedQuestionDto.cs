using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemBLL.DTOs.AdminExamDtos
{
    public class CreatedQuestionDto
    {
        string questionText { get; set; }
        decimal marks { get; set; }

        List<GetAdminChoiceDto> ChoicesAdded { get; set; } = new List<GetAdminChoiceDto>();
    }
}
