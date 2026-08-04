using Microsoft.AspNetCore.Builder;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Infra.Middleware.Swagger
{
    public static class SwaggerUI
    {
        public static void AddSwaggerUI(IApplicationBuilder app)
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Ecommerce App API V1");
            });
        }
    }

}
