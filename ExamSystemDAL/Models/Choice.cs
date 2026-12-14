using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemDAL.Models
{
    public class Choice:BaseEntity
    {

        public string ChoiceText { get; set; } = null!;
        public bool IsCorrect { get; set; }


        //Navigation

        public ICollection<AttemptAnswer> AttemptAnswers { get; set; }= new List<AttemptAnswer>();
        ////
        
        public int QuestionId {  get; set; }
        public Question Question { get; set; } = null!;

    }
}
