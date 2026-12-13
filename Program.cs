using GiayPho.Data;
using GiayPho.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("GiayPho");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException(
        "Set the SQL Server connection string 'ConnectionStrings:GiayPho' with .NET user-secrets or an environment variable.");

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContextFactory<GiayPhoDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddSingleton<UserStore>();
builder.Services.AddSingleton<ProductStore>();
builder.Services.AddSingleton<OrderStore>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.AccessDeniedPath = "/Auth/Denied";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
    });

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<GiayPhoDbContext>();
    DatabaseInitializer.Initialize(db);
    scope.ServiceProvider.GetRequiredService<UserStore>().Initialize(app.Environment.ContentRootPath);
}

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

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
