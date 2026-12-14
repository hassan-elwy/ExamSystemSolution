using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemDAL.Models
{
    public class ExamAttempt : BaseEntity
    {

        public decimal TotalMarks {  get; set; }

        [Range(0, 100)]
        public decimal Percentage { get; set; }

        
        public DateTime StartedAt { get; set; }
        public DateTime? EndedAt {  get; set; }

        public decimal Score { get; set; }

        public string Status { get; set; } = null!;
        

        //Navigation 
       
        public int ExamID { get; set; }

        public Exam Exam { get; set; } = null!;


        //--------------//

        public int UserID { get; set; }

        public User User { get; set; } = null!;



        //-----------------//
        public ICollection<AttemptAnswer> AttemptAnswers { get; set; } = new List<AttemptAnswer>();

    }
}
