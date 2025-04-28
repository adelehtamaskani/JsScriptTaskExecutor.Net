using Microsoft.EntityFrameworkCore;
using NuGet.Configuration;
using ScriptTaskExecutor.Net.Contexts;
using ScriptTaskExecutor.Net.Models.ScriptExecutor;
using ScriptTaskExecutor.Net.Models.Services.ScriptTasks;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IDatabaseContext, DatabaseContext>();
builder.Services.AddDbContext<DatabaseContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IScriptTasksServices, ScriptTasksServices>();
builder.Services.AddScoped<IScriptTaskExecutor, ScriptTaskExecutor.Net.Models.ScriptExecutor.ScriptTaskExecutor>();

var settings = builder.Configuration.GetSection("ScriptTask").Get<ScriptTaskSettings>();
// Convert to absolute path
settings.LibrariesPath = Path.Combine(builder.Environment.ContentRootPath, settings.LibrariesPath);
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
