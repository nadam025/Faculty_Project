using Lab1.Context;
using Lab1.Middleware;
using Lab1.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore; 
using NLog.Web;

namespace Lab1
{
    public class Program
    {
        public static void Main(string[] args)
        {


            var builder = WebApplication.CreateBuilder(args);

            // Configure NLog
            builder.Host.UseNLog();

            builder.Services.AddControllersWithViews();
            builder.Services.AddMemoryCache();

            // Database Context
            builder.Services.AddDbContext<CompanyContext>(options =>
                options.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=ITIBNSmvc;Trusted_Connection=true;Encrypt=false"));

            // Identity
            builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 6;
            })
            .AddEntityFrameworkStores<CompanyContext>()
            .AddDefaultTokenProviders();

            // Generic Repository
            builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            // Cookie settings for Authentication
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Account/AccessDenied";
            });

            var app = builder.Build();

    
            app.UseMiddleware<ExceptionMiddleware>();

            // 2. Rate Limiting
            app.UseMiddleware<RateLimitingMiddleware>();

            // 3. Logging
            app.UseMiddleware<LoggingMiddleware>();

            // 4. Exception Handler ··‹ Production
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }

            // 5. Static Files
            app.UseStaticFiles();

            // 6. Routing
            app.UseRouting();

            // 7. Authentication & Authorization («· — Ì» „Â„!)
            app.UseAuthentication();
            app.UseAuthorization();

            // 8. Map Controllers
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");


            using (var scope = app.Services.CreateScope())
            {
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

                string[] roles = new[] { "Admin", "Instructor", "Student" };
                foreach (var role in roles)
                {
                    if (!roleManager.RoleExistsAsync(role).GetAwaiter().GetResult())
                        roleManager.CreateAsync(new IdentityRole(role)).GetAwaiter().GetResult();
                }
            }


            app.Run();
        }
    }
}