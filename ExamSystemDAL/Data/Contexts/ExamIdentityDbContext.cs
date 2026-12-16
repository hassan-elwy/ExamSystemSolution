using ExamSystemDAL.Models.IdentityModule;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemDAL.Data.Contexts
{
    public class ExamIdentityDbContext:IdentityDbContext<Appuser>
    {
        public ExamIdentityDbContext(DbContextOptions<ExamIdentityDbContext> options):base(options) { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<Appuser>().ToTable("AppUsers");
            builder.Entity<Appuser>().HasIndex(u => u.AppId).IsUnique();

        }
    
    }
}
