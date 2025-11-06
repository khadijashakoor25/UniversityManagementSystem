using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ASSUGNMENT_MODULE_2.Repositories
{
    public interface IRepository<T> where T : class
    {

        IQueryable<T> GetAll();
        T GetById(int id);
        IQueryable<T> Find(Expression<Func<T, bool>> predicate);
        //predicate - a condition used in queries - like a filter
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
    }
}
