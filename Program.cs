using CadastroFaculdade.Data;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace CadastroFaculdade
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                ?? "Data Source=faculdade.db";

            builder.Services.AddControllersWithViews();
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Account/Login";
                    options.AccessDeniedPath = "/Account/Login";
                    options.Cookie.Name = "CadastroFaculdade.Auth";
                    options.Cookie.HttpOnly = true;
                    options.Cookie.SameSite = SameSiteMode.Lax;
                    options.ExpireTimeSpan = TimeSpan.FromHours(8);
                    options.SlidingExpiration = true;
                });

            var app = builder.Build();
            var bootstrapConfigured = DatabaseInitializer.Initialize(
                connectionString,
                builder.Configuration["BootstrapEmployee:Username"],
                builder.Configuration["BootstrapEmployee:Password"]);

            if (!bootstrapConfigured)
            {
                app.Logger.LogWarning(
                    "Nenhuma conta inicial foi configurada. Defina BootstrapEmployee:Username e BootstrapEmployee:Password para criar o primeiro funcionário.");
            }

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
