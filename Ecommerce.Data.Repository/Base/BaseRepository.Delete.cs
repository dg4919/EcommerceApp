using Ecommerce.Data.Entity.Models.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Data.Repository.Base
{
    public abstract partial class BaseRepository<T> where T : BaseEntity
    {
        // delete single record
        public async Task<T> DeleteAsync(
            T entity)
        {
            if (entity == null) throw new ArgumentNullException("entity not found");

            _dbset.Remove(entity);
            await SaveAsync();

            return entity;
        }

        public async Task DeleteAsync(
            IEnumerable<T> entities)
        {
            if (entities.Count() == 0) throw new ArgumentNullException("entity not found");

            _dbset.RemoveRange(entities);       // directly contain a list of record
            await SaveAsync();
        }
    }

}
