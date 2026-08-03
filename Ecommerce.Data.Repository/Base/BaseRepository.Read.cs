using Ecommerce.Data.Entity.Models.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Ecommerce.Data.Repository.Base
{
    public abstract partial class BaseRepository<T> where T : BaseEntity
    {
        // we can't return type: Task<IQueryable<T>>, so returning in form of list
        public async Task<IEnumerable<T>> GetAllAsync()
            => await _dbset.ToListAsync();

        public async Task<T> FindByIdAsync(long id)
            => await _dbset.FindAsync(id);     // to find record using identity value > i.e is on each table

        public async Task<IEnumerable<T>> FindByExpressionAsync(Expression<Func<T, bool>> predicate)
            => await _dbset.Where(predicate).ToListAsync();

    }
}
