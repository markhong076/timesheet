using Microsoft.EntityFrameworkCore;
using Timesheet.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
var cfg = builder.Configuration;

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseNpgsql(cfg.GetConnectionString("Default")
        ?? throw new InvalidOperationException("Missing ConnectionStrings:Default")));

var app = builder.Build();
app.MapGet("/health", () => new { ok = true });
app.Run();