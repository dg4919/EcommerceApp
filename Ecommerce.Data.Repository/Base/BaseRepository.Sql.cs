using Ecommerce.Data.Entity.Models.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Data.Repository.Base
{
    public abstract partial class BaseRepository<T> where T : BaseEntity
    {
        public async Task<IEnumerable<TEntity>> ExecuteQuery<TEntity>(string sqlQuery, params object[] parameters)
        {
            var res = await _dbContext.ExecuteQueryAsync<TEntity>(sqlQuery, parameters);
            return res;
        }
    }
}
