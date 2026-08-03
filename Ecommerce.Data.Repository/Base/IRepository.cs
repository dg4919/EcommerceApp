using Ecommerce.Data.Entity.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Ecommerce.Data.Repository.Base
{
    public interface IRepository<T> : IDisposable where T : BaseEntity    // methods of base repositry
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> FindByIdAsync(long id);
        Task<IEnumerable<T>> FindByExpressionAsync(Expression<Func<T, bool>> predicate);

        Task<T> CreateAsync(T entity);
        Task CreateAsync(IEnumerable<T> entities);

        Task<T> DeleteAsync(T entity);
        Task DeleteAsync(IEnumerable<T> entities);

        Task<T> UpdateAsync(T entity);
        Task UpdateAsync(IEnumerable<T> entities);

        Task SaveAsync();       // task used for void type

        Task<IEnumerable<TEntity>> ExecuteQuery<TEntity>(string sqlQuery, params object[] parameters);
    }
}
