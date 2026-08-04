using Ecommerce.Data.Context;
using Ecommerce.Infra.Middleware;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddDependency();
builder.Services.AddDbContextDependency(builder.Configuration);
builder.Services.AddSwaggerDoc();
builder.Services.AddConfiguration();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
}

app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
