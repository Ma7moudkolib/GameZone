
using GameZone.Data;
using GameZone.Data.Games;
using GameZone.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
string connectionstring = builder.Configuration.GetConnectionString("DefaultConnection")!;
builder.Services.AddDbContext<AppDbContext>
    (options => options.UseSqlServer(connectionstring));

builder.Services.AddControllersWithViews();
builder.Services.AddScoped<ICategoryServices , CategoryServices>();
builder.Services.AddScoped<IDeviceService , DeviceService>();
builder.Services.AddScoped<IGamesServices, GamesServices>();
builder.Services.AddScoped<GamesRepository>();

var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
   
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
