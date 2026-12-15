using ExamSystemDAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystemDAL.Reposatory.interfaces
{
    public interface IGenericReposatory<TModel> where TModel:BaseEntity,new()
    {

        public  Task<List<TModel>> GetAll();
        public Task<TModel?> GetById(int id);
        public void Add(TModel AddedModel);
        public void Update(TModel UpdatedModel);
        public void Delete(TModel DeletedModel);

    }
}
