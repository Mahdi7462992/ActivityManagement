using ActivityManagement.ApplicationServices.Contracts;
using ActivityManagement.ApplicationServices.Services;
using ActivityManagement.Models;
using ActivityManagement.Models.Services.Contracts;
using ActivityManagement.Models.Services.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddScoped<IDailyRepository, DailyRepository>();
builder.Services.AddScoped<IDailyService, DailyService>();
builder.Services.AddScoped<ActivityManagementDbContext>();
builder.Services.AddSwaggerGen();

#region [- Connectionstring() -]

builder.Services.AddDbContext<ActivityManagementDbContext>(
    options => options.UseSqlServer(
        builder.Configuration.GetConnectionString("Default")
        ));

#endregion


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "ActivityManagement v1");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
