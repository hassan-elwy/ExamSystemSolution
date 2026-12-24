using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemBLL.DTOs.AdminExamDtos
{
    public class DashBoardDTO
    {
        public int examCount {  get; set; }
        public int studentCount { get; set; }
        public int attemptCount {  get; set; }
    }
}
