using FluentValidation;
using Hahn.CleanArch.Application.Common.Behaviors;
using Hahn.CleanArch.Application.Tasks.Commands.CreateTask;
using Hahn.CleanArch.Infrastructure.DI;
using Hahn.CleanArch.Infrastructure.Persistence;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
// Resolve the TaskStatus name clash explicitly
using DomainTaskStatus = Hahn.CleanArch.Domain.Tasks.TaskStatus;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // -----------------------------
        // Database Context (EF Core)
        // -----------------------------
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                builder.Configuration.GetConnectionString("DefaultConnection"),
                sql => sql.MigrationsAssembly("Hahn.CleanArch.Infrastructure") // migrations assembly
            ));

        // -----------------------------
        // MVC & Swagger
        // -----------------------------
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        // -----------------------------
        // MediatR (CQRS)
        // -----------------------------
        builder.Services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(CreateTaskCommand).Assembly));

        // -----------------------------
        // FluentValidation
        // -----------------------------
        builder.Services.AddValidatorsFromAssembly(typeof(CreateTaskCommand).Assembly);

        // Pipeline behaviors
        builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        // -----------------------------
        // Infrastructure DI
        // -----------------------------
        builder.Services.AddInfrastructure(builder.Configuration);

        var app = builder.Build();

        // -----------------------------
        // Middleware
        // -----------------------------
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}