using Scalar.AspNetCore;
using Repositories;
using Models;
using DTOs;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddLogging();
builder.Services.AddDbContext<ITaskContext, TaskContext>(optionsBuilder =>
{
    optionsBuilder.UseSqlite("Data Source=./Tasks.db");
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
