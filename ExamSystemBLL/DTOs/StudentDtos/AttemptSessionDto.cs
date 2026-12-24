using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemBLL.DTOs.StudentDtos
{
    public class AttemptSessionDto
    {
        public int attemptId { get; set; }
        public int examId { get; set; }
        public string examTitle { get; set; }
        public int durationMinutes { get; set; }

        public int remainingSeconds { get { return durationMinutes * 60; } }

        public List<AttemptQuestionDto> questions { get; set; } = new List<AttemptQuestionDto>();

        public List<SavedAnswerDto> savedAnswers { get; set; }= new List<SavedAnswerDto>();
    }
}
