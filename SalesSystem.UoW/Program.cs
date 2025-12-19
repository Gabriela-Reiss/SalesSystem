using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using SalesSystem.UoW.Context;
using SalesSystem.UoW.Repositories.Implementations;
using SalesSystem.UoW.Repositories.Interfaces;
using SalesSystem.UoW.Services;
using SalesSystem.UoW.UoW;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<SalesSystemDbContext>(options=>
options.UseSqlServer(connectionString));



builder.Services.AddScoped<IUnityOfWork, UnityOfWork>();
builder.Services.AddScoped<ClienteService>();


builder.Services.AddControllers().AddJsonOptions(x =>
{
    // Esta linha mágica resolve o problema do loop infinito
    x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});

// Add services to the container.
builder.Services.AddControllersWithViews();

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
