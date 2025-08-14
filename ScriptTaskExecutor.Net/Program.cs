using Microsoft.EntityFrameworkCore;
using ScriptTaskExecutor.Engine;
using ScriptTaskExecutor.Engine.Executors;
using ScriptTaskExecutor.Engine.Models;
using ScriptTaskExecutor.Net;
using ScriptTaskExecutor.Net.Contexts;
using ScriptTaskExecutor.Net.Services.ScriptTasks;
using System;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IDatabaseContext, DatabaseContext>();
builder.Services.AddDbContext<DatabaseContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IScriptTasksServices, ScriptTasksServices>();

var settings = builder.Configuration.GetSection("ScriptTask").Get<ScriptTaskSettingsDto>();
// Convert to absolute path
settings.LibrariesPath = Path.IsPathRooted(settings.LibrariesPath)
            ? settings.LibrariesPath
            : Path.Combine(builder.Environment.ContentRootPath, settings.LibrariesPath);

//settings.LibrariesPath = Path.Combine(builder.Environment.ContentRootPath, settings.LibrariesPath);

builder.Services.AddScriptTaskExecutor(settings.LibrariesPath);

builder.Services.AddSingleton(settings);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
