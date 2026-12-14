using ExamSystemDAL.Data.Contexts;
using ExamSystemDAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemDAL.Data.Configurations
{
    public class ExamAttemptConfiguration : IEntityTypeConfiguration<ExamAttempt>
    {
        public void Configure(EntityTypeBuilder<ExamAttempt> builder)
        {
            builder.HasOne(ExA => ExA.Exam).WithMany(ex => ex.ExamAttempts).HasForeignKey(ExA => ExA.ExamID);

            builder.HasOne(ExA => ExA.User).WithMany(U => U.ExamAttempts).HasForeignKey(ExA => ExA.UserID)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Property(x => x.StartedAt).HasDefaultValueSql("GetDate()");

            builder.ToTable(t => { 
                t.HasCheckConstraint("CheckExamsAttemptPercentage", "Percentage BETWEEN 0 AND 100");
                t.HasCheckConstraint("CheckExamsAttemptTotalMarks", "TotalMarks >= 0");
            });

        }
    }
}
