using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemDAL.Models
{
    public  class Question : BaseEntity
    {
       

        public string QuestionText { get; set; } = null!;

        public decimal Marks { get; set; }

        public int DisplayOrder { get; set; }

        //Navigation
        
        public int ExamId { get; set; }

        public Exam Exam { get; set; } = null!;


        //-----------------//
        public ICollection<AttemptAnswer> AttemptAnswers { get; set; } = new List<AttemptAnswer>();

        //-----------------//

        public ICollection<Choice> Choices { get; set; } = new List<Choice>();

        

        


    }
}
