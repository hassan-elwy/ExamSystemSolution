using ExamSystemDAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemBLL.DTOs.AdminExamDtos
{
    public class GetAdminQuestionDto
    {
        public int id {  get; set; }
        public int ExamId { get; set; }
        public string QuestionText { get; set; } = null!;

        public decimal Marks { get; set; }

        public int DisplayOrder { get; set; }

        public List<GetAdminChoiceDto> Choices { get; set; }=new List<GetAdminChoiceDto>();

        


    }
}
