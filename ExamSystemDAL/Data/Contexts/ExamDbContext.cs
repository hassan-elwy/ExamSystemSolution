using ExamSystemDAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemDAL.Data.Contexts
{
    public class ExamDbContext:DbContext
    {
        public ExamDbContext(DbContextOptions<ExamDbContext> options):base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Exam>()
                .HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        
        public DbSet<User> Users{ get; set; }
        public DbSet<Exam> Exams{ get; set; }
        public DbSet<Question> Questions{ get; set; }
        public DbSet<Choice> Choices{ get; set; }
        public DbSet<ExamAttempt> ExamAttempts{ get; set; }
        public DbSet<AttemptAnswer> Attemptanswers { get; set; }
    }
}
