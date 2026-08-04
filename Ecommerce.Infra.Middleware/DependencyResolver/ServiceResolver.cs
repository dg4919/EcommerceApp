using Ecommerce.Service;
using Microsoft.Extensions.DependencyInjection;

namespace Ecommerce.Infra.Middleware.DependencyResolver
{
    public class ServiceResolver
    {
        public static void Resolve(IServiceCollection services)
        {
            services.AddScoped<IProductService, ProductService>();

        }
    }
}
