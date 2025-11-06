using ASSUGNMENT_MODULE_2.Data;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ASSUGNMENT_MODULE_2.Repositories
{
    public class RepositoryBase<T> : IRepository<T> where T : class // actual implementation , but abstract class
    {
        protected readonly DataContext _context; //classs connects to database
        protected readonly DbSet<T> _dbSet; //give direct access to the correct table
        protected RepositoryBase(DataContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public virtual IQueryable<T> GetAll() //linq qrs translated to sql where possible
        {
            return _dbSet;
        }

        public virtual T GetById(int id)
        {
            return _dbSet.Find(id);

        }
        public virtual IQueryable<T> Find(Expression<Func<T, bool>> predicate)
        {
            return _dbSet.Where(predicate);
        }
        public virtual void Add(T entity)
        {
            _dbSet.Add(entity);
        }
        public virtual void Update(T entity)
        {
            var attached = _context.Entry(entity);
            if (attached.State == EntityState.Detached)
            {
                _dbSet.Attach(entity);
            }
            attached.State = EntityState.Modified;
        }

        public virtual void Delete(T entity)
        {
            if (_context.Entry(entity).State == EntityState.Detached)
            {
                _dbSet.Attach(entity);
            }
            _dbSet.Remove(entity);
        }

    }
}
