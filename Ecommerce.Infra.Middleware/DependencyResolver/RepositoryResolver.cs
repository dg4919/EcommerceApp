using Ecommerce.Data.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace Ecommerce.Infra.Middleware.DependencyResolver
{
    public class RepositoryResolver
    {
        public static void Resolve(IServiceCollection services)
        {
            services.AddScoped<IProductRepository, ProductRepository>();
        }
    }
}
