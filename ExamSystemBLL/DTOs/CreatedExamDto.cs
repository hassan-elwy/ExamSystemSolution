using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemBLL.DTOs
{
    internal class CreatedExamDto
    {
        string Title=null!;
        string? Description;

        int DurationInMinutes;

        decimal passingPercentage;
    }
}
