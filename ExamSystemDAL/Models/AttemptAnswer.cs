using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemDAL.Models
{
    public class AttemptAnswer:BaseEntity
    {
        public int Id { get; set; }

        public bool IsCorrect { get; set; }


        //Navigations properties

        public int? ChoiceId { get; set; }

        public Choice? Choice { get; set; }

        //////
        
        public int QuestionId { get; set; }

        public Question Question { get; set; } = null!;

        //////
        
        public int ExamAttemptId  { get; set; }

        public ExamAttempt ExamAttempt { get; set; } = null!;
        ///////


    }
}
