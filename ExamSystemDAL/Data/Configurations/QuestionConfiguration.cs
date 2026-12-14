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
    public class QuestionConfiguration : IEntityTypeConfiguration<Question>
    {
        public void Configure(EntityTypeBuilder<Question> builder)
        {
            builder.HasOne(Q => Q.Exam).WithMany(ex => ex.Questions).HasForeignKey(Q => Q.ExamId);

            builder.ToTable(tb => tb.HasCheckConstraint("CheckMarks", "marks >= 0"));
        }
    }
}
