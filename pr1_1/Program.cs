using pr1_1.Services;
using pr1_1.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IEveningMovieService, EveningMovieService>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("MoviesDb"));

var app = builder.Build();

app.UseStaticFiles();

app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Evening}/{action=Index}/{id?}");

app.Run();