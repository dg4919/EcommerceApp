using Ecommerce.Data.Configuration;
using Ecommerce.Data.Entity.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Data.Context
{
    public class EcommerceDbContext :  DbContext
    {
        public EcommerceDbContext(DbContextOptions<EcommerceDbContext> options) :
           base(options)
        { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.AddEntityConfigurationsFromAssembly();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            //optionsBuilder.UseLazyLoadingProxies();
        }

        public async Task<IEnumerable<TEntity>> ExecuteQueryAsync<TEntity>(string sqlQuery, params object[] parameters)
        {
            // This method is a placeholder for raw SQL execution
            // Entity Framework Set<T>() requires reference types
            // If you need this functionality, implement it as an extension or use FromSqlRaw on specific DbSets
            throw new NotImplementedException("Use FromSqlRaw on specific DbSet instead");
        }

        public DbSet<Order> Orders { get; set; }
        public DbSet<Product> Products { get; set; }
    }
}
