using AutoMapper;
using Ecommerce.Bus.Mapper;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace Ecommerce.Infra.Middleware
{
    public static class Configuration
    {
        public static void Register(IServiceCollection services)
        {
            // add CORS
            services.AddCors(options =>
            {
                options.AddDefaultPolicy(builder =>
                builder
                    .WithOrigins("https://localhost:44307")
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .AllowCredentials());
            });

            // AutoMapper Config - Register the IMapper as a singleton
            var mapper = AutoMapperConfiguration.RegisterMappings();
            services.AddSingleton(mapper);

            // MediatR config - Updated API for MediatR 14.x
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(AppDomain.CurrentDomain.Load("Ecommerce.Bus"));
            });
        }
    }

}
