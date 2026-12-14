using ExamSystemDAL.Models.enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemDAL.Models
{
    public class User : BaseEntity
    {

        
        public DateTime CreatedAt { get; set; }

        [Range(2,20)]
        public string FirstName { get; set; } = null!;
        
        [Range(2,20)]
        public string LastName { get; set; } = null!;

        [MaxLength(100)]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [PasswordPropertyText]
        public string PasswordHash { get; set; } = null!;

        
        public Roles Role { get; set; }


        //Navigation


        public ICollection<Exam>? AssignedExams { get; set; }
        public ICollection<ExamAttempt>? ExamAttempts { get; set; }
    }
}
