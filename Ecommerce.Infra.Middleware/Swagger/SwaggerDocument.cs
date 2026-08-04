using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;

namespace Ecommerce.Infra.Middleware.Swagger
{
    public static class SwaggerDocument
    {
        public static void AddSwaggerDoc(IServiceCollection services)
        {
            string swaggerDescription = "JWT Authorization header using the Bearer scheme. \r\n\r\n"
                                      + "Enter 'Bearer' [space] and then your token in the text input below. \r\n\r\n"
                                      + "Example: Bearer 12345abcdef";

            services.AddSwaggerGen(swagger =>
            {
                swagger.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Ecommerce App API",
                    Version = "v1"
                });
                swagger.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = swaggerDescription,
                });
                swagger.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                          new OpenApiSecurityScheme
                            { 
                                Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = "Bearer"
                                }
                            },
                            new string[] {}

                    }
                });
            });
        }
    }
}
