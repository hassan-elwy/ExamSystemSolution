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
    public class ExamConfiguration : IEntityTypeConfiguration<Exam>
    {
        public void Configure(EntityTypeBuilder<Exam> builder)
        {


            builder.HasOne(Ex => Ex.Creator).WithMany(U => U.AssignedExams).HasForeignKey(Ex => Ex.CreatorID);

            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GetDate()");

            builder.ToTable(t =>
            {

                t.HasCheckConstraint("ChecKPassingPercentage", "PassingPercentage BETWEEN 0 AND 100");
                t.HasCheckConstraint("CheckDuration", "DurationInMinutes > 0 ");
            }
            );

        }
    }
}
