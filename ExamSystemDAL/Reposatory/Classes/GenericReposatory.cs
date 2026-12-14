using ExamSystemDAL.Data.Contexts;
using ExamSystemDAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemDAL.Reposatory.Classes
{
    internal class GenericReposatory<T> where T:BaseEntity
    {
        private readonly ExamDbContext _context;

        public GenericReposatory(ExamDbContext dbContext)
        { _context= dbContext; }





    }
}
