using Ecommerce.Data.Entity.Models.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Data.Repository.Base
{
    public abstract partial class BaseRepository<T> where T : BaseEntity
    {
        public async Task<T> UpdateAsync(
            T entity)
        {
            if (entity == null) throw new ArgumentNullException("entity not found");

            _dbset.Update(entity);
            await SaveAsync();

            return entity;
        }

        public async Task UpdateAsync(
            IEnumerable<T> entities)
        {
            if (entities.Count() == 0) throw new ArgumentNullException("entity not found");

            _dbset.UpdateRange(entities);
            await SaveAsync();
        }
    }

}
