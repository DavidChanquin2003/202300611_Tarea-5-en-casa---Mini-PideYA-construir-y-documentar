using System.Globalization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using PideYa.Application.Interfaces;
using PideYa.Application.Services;
using PideYa.Infrastructure.Persistence;
using PideYa.Infrastructure.Repositories;

var culturaGt = new CultureInfo("es-GT");
culturaGt.NumberFormat.CurrencySymbol = "Q";
CultureInfo.DefaultThreadCurrentCulture = culturaGt;
CultureInfo.DefaultThreadCurrentUICulture = culturaGt;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Cuenta/Ingresar";
        options.AccessDeniedPath = "/Cuenta/Ingresar";
        options.Cookie.Name = "PideYa.Auth";
    });

builder.Services.AddDbContext<PideYaDb>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("PideYa")));

builder.Services.AddScoped<IPedidoRepository, PedidoRepositoryEf>();
builder.Services.AddScoped<IProductoRepository, ProductoRepositoryEf>();
builder.Services.AddScoped<IPedidoService, PedidoService>();
builder.Services.AddScoped<IMenuService, MenuService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PideYaDb>();
    await PideYaSeed.InicializarAsync(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Menu}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
