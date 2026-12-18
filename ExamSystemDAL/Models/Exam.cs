using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemDAL.Models
{
    public class Exam:BaseEntity
    {
      
        public DateTime CreatedAt { get; set; }

        [MaxLength(50)]
        public string Title { get; set; } = null!;

        [MaxLength(300)]

        public string? Description { get; set; } 

        [Range(0,100)]
        public decimal PassingPercentage { get; set; }

        public bool IsPublished { get; set;}

        public int DurationInMinutes { get; set; }

        public bool IsDeleted { get; set; }

       

        //Navigation

        public int CreatorID { get; set; }

        public User Creator { get; set; } = null!;


        //------------//
        public ICollection<Question> Questions { get; set; } = new List<Question>();


        public ICollection<ExamAttempt> ExamAttempts { get; set; } = new List<ExamAttempt>();
       
    }
}
