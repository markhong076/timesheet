using Microsoft.EntityFrameworkCore;
using Timesheet.Infrastructure;
using Timesheet.Application.Services;
using Timesheet.Application.Services.Interfaces;
using Timesheet.Infrastructure.Repositories;
using Timesheet.Infrastructure.Repositories.Interfaces;

var builder = WebApplication.CreateBuilder(args);
var cfg = builder.Configuration;

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseNpgsql(cfg.GetConnectionString("Default")
        ?? throw new InvalidOperationException("Missing ConnectionStrings:Default")));

builder.Services.AddControllers(); // <-- MVC controllers

// Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITimesheetRepository, TimesheetRepository>();
builder.Services.AddScoped<ILineItemRepository, LineItemRepository>();

// Services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITimesheetService, TimesheetService>();

var app = builder.Build();
app.MapControllers(); // <-- enable attribute-routed controllers
app.Run();
