using Ecommerce.Infra.Middleware.DependencyResolver;
using Ecommerce.Infra.Middleware.Swagger;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Infra.Middleware
{
    public static class MiddlewareContainerExtension
    {
        public static void AddDependency(this IServiceCollection services)
            => DependencyConfig.Register(services);

        public static void AddDbContextDependency(this IServiceCollection services, IConfiguration configuration)
           => DependencyConfig.Register(services, configuration);

        public static void AddConfiguration(this IServiceCollection services)
         => Configuration.Register(services);

        public static void AddSwaggerDoc(this IServiceCollection services)
          => SwaggerConfig.Register(services);

        public static void UseSwaggerUI(this IApplicationBuilder app)
           => SwaggerConfig.Register(app);
    }
}
