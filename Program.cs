using HelmuthsCerealApp.Data;
using Microsoft.EntityFrameworkCore;
using HelmuthsCerealApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<CerealDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("Cereal") ?? throw new InvalidOperationException("Connection string 'Cereal' is missing.")));
builder.Services.AddScoped<CerealCsvImporter>();

builder.Services.AddDbContext<AuthDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("UserAuth")
        ?? throw new InvalidOperationException(
            "Connection string 'UserAuth' is missing.")));

builder.Services
    .AddIdentity<IdentityUser, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    })
    .AddEntityFrameworkStores<AuthDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/Login";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});

builder.Services.AddAuthorization(options =>
{
    // Endpoints require login unless explicitly marked [AllowAnonymous].
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<CerealDbContext>();

    await db.Database.MigrateAsync();
    app.Logger.LogInformation("EF Core migrations applied.");

    var authDb = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
    await authDb.Database.MigrateAsync();

    if (Environment.GetEnvironmentVariable("IMPORT_CEREAL_CSV") == "true")
    {
        var importer = scope.ServiceProvider.GetRequiredService<CerealCsvImporter>();
        var csvPath = Path.Combine(
            app.Environment.ContentRootPath,
            "files",
            "cereal.csv");

        var result = await importer.ImportAsync(csvPath);

        app.Logger.LogInformation(
            "Import finished: {Inserted} inserted, {Updated} updated",
            result.Inserted,
            result.Updated);
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapStaticAssets();
app.MapControllers();
app.MapStaticAssets().AllowAnonymous();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();