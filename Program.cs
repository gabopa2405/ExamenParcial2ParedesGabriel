using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PrimeVideo.Data;
using AppRoleManager = Microsoft.AspNetCore.Identity.RoleManager;
using AppUserManager = Microsoft.AspNetCore.Identity.UserManager;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages(); // Necesario para las vistas de Areas/Identity/Pages

builder.Services.AddDbContext<PrimevideoContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PrimevideoConnection")));

// Configuración de Identity con soporte para Roles
builder.Services.AddIdentity(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<PrimevideoContext>()
.AddDefaultTokenProviders()
.AddDefaultUI();

var app = builder.Build();

// Creación automática de tablas, Roles y Usuario Admin al iniciar
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<PrimevideoContext>();
    await context.Database.MigrateAsync(); // Crea/actualiza las tablas en PostgreSQL

    var roleManager = scope.ServiceProvider.GetRequiredService<AppRoleManager>();
    var userManager = scope.ServiceProvider.GetRequiredService<AppUserManager>();

    string[] roles = { "Admin", "Usuario" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    var adminEmail = "admin@primevideo.com";
    var adminUser = await userManager.FindByEmailAsync(adminEmail);
    if (adminUser == null)
    {
        adminUser = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
        await userManager.CreateAsync(adminUser, "Admin123*");
        await userManager.AddToRoleAsync(adminUser, "Admin");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication(); // Debe ir siempre antes de UseAuthorization
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages(); // Habilita las rutas /Identity/Account/Login y Register

app.Run();
