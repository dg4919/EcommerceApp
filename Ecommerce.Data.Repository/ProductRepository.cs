using Ecommerce.Data.Context;
using Ecommerce.Data.Entity.Models;
using Ecommerce.Data.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Data.Repository
{
    public class ProductRepository : BaseRepository<Product>, IProductRepository
    {
        public ProductRepository(EcommerceDbContext dbContext) : base(dbContext) { }

        //public async Task<Product> FindByUniqueId(Guid Id)
        //{
        //    var product = await _dbset.SingleOrDefaultAsync(x => x.Id == Id);
        //    return product;
        //}
    }
}
