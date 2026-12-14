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
    public class AttemptAnswerConfiguration : IEntityTypeConfiguration<AttemptAnswer>
    {
        public void Configure(EntityTypeBuilder<AttemptAnswer> builder)
        {

            builder.HasOne(x => x.Choice).WithMany(x => x.AttemptAnswers).HasForeignKey(x => x.ChoiceId)
                .OnDelete(DeleteBehavior.NoAction);


            builder.HasOne(x => x.Question).WithMany(x => x.AttemptAnswers).HasForeignKey(x => x.QuestionId)
                .OnDelete(DeleteBehavior.NoAction);


            builder.HasOne(x => x.ExamAttempt).WithMany(x => x.AttemptAnswers).HasForeignKey(x => x.ExamAttemptId);

            builder.HasIndex(x => new{ x.ExamAttemptId, x.QuestionId}).IsUnique();
        }
    }
}
