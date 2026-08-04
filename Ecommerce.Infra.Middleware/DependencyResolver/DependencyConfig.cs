using Ecommerce.Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Infra.Middleware.DependencyResolver
{
    public static class DependencyConfig
    {
        public static void Register(IServiceCollection services)
        {
            RepositoryResolver.Resolve(services);
            ServiceResolver.Resolve(services);
        }

        public static void Register(IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            services.AddDbContext<EcommerceDbContext>(options =>
              options.UseSqlServer(connectionString));
        }
    }

}
