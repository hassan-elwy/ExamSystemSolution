using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemBLL.DTOs.StudentDtos
{
    public class AttemptSessionDto
    {
        public int attemptID { get; set; }
        public int examId { get; set; }
        public string examTitle { get; set; }
        public int DurationInMinutes { get; set; }

        public int RemainingSeconds { get { return DurationInMinutes * 60; } }

        public List<AttemptQuestionDto> attemptQuestions { get; set; } = new List<AttemptQuestionDto>();

        public List<SavedAnswerDto> SavedAnswers { get; set; }= new List<SavedAnswerDto>();
    }
}
