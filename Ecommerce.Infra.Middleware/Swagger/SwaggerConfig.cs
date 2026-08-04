using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Infra.Middleware.Swagger
{
    public static class SwaggerConfig
    {
        public static void Register(IServiceCollection services)
            => SwaggerDocument.AddSwaggerDoc(services);

        public static void Register(IApplicationBuilder app)
            => SwaggerUI.AddSwaggerUI(app);
    }

}
