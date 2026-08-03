using Ecommerce.Data.Entity.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ecommerce.Data.Repository.Base
{
	public abstract partial class BaseRepository<T> where T : BaseEntity
	{
		// if we perform DML operation into multiple tables/bulk insert in a single table in a method
		// then we will pass save = false & call save() explicitly
		public async Task<T> CreateAsync(
			T entity)  // default value set to true
		{
			if (entity == null) throw new ArgumentNullException("entity not found");

			_dbset.Add(entity);
			await SaveAsync();         // save changes after delete record

			return entity;
		}

		public async Task CreateAsync(
		   IEnumerable<T> entities)  // default value set to true
		{
			if (entities.Count() == 0) throw new ArgumentNullException("entity not found");

			_dbset.AddRange(entities);
			await SaveAsync();
		}
	}
}
