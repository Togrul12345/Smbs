using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Smbs.Domain.Interfaces
{
    public interface IRepository<T> where T:class
    {
        Task Create(T entity);
        Task Update(T entity);
        Task Delete(T entity);
        Task<List<T>> GetAll();
        Task<T> GetById(int id);
        Task<List<T>> Where(Expression<Func<T, bool>> predicate);

    }
}
