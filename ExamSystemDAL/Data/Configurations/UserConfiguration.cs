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
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(x => x.Id);

            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("CheckEmail", "Email like '_%@_%._%'  ");
              
            });

           builder.HasIndex(x=>x.Email).IsUnique();

            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GetDate()");



        }
    }
}
