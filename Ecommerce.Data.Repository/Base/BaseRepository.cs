using Ecommerce.Data.Context;
using Ecommerce.Data.Entity.Models.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Data.Repository.Base
{
    public abstract partial class BaseRepository<T> : IRepository<T> where T : BaseEntity
    {
        public EcommerceDbContext _dbContext;
        public readonly DbSet<T> _dbset;

        public BaseRepository(EcommerceDbContext dbContext)
        {
            _dbContext = dbContext;
            _dbset = _dbContext.Set<T>();
        }

        public async Task SaveAsync()
            => await _dbContext.SaveChangesAsync();


        //****************************  Clean up Recources ************************************
        protected async void DisposeAsync(bool disposing)
        {
            if (disposing)
            {
                if (_dbContext != null)
                {
                    await _dbContext.DisposeAsync();
                    _dbContext = null;
                }
            }
        }

        // to clean up the recources,when this class finish its work OR no longer in use
        public void Dispose()
        {
            DisposeAsync(true);
            GC.SuppressFinalize(this);
        }

    }

}
