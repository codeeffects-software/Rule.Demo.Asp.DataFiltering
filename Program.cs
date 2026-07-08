using Microsoft.EntityFrameworkCore;
using CodeEffects.Demo.Asp.Filter.Entities;
using CodeEffects.Demo.Asp.Filter.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<Store>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<DataSources>();

var app = builder.Build();

app.UseStaticFiles();
Api.MapEndpoints(app);
app.MapFallbackToFile("index.html");

app.Run();