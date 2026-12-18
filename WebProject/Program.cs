using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Services.Interfaces;
using WebProject.Data.DataSeeding;
using WebProject.Data.Models;
using WebProject.Services;
using WebProject.Services.Interfaces;

namespace WebProject
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            var connectionString =
                builder.Configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

            
            builder.Services.AddDbContext<WebProjectDbContext>(options =>
                options.UseSqlServer(connectionString));
            //  builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
                {
                   
                    options.SignIn.RequireConfirmedAccount = false;
                    //removing most password requirements.
                    options.Password.RequireDigit = false;
                    options.Password.RequiredUniqueChars = 1;
                    options.Password.RequireLowercase = false;
                    options.Password.RequireNonAlphanumeric = false;
                    options.Password.RequireUppercase = false;
                    options.Password.RequiredLength = 4;
                })
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<WebProjectDbContext>();
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<IPlayerService, PlayerService>();
            builder.Services.AddScoped<ICombatService, CombatService>();
            builder.Services.AddScoped<IShopService, ShopService>();
            builder.Services.AddScoped<IItemHelperService, ItemHelperService>();
            builder.Services.AddScoped<IAdminService, AdminService>();


            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                WebProjectDbContext context = services.GetRequiredService<WebProjectDbContext>();
                context.Database.Migrate();
                string adminEmail = app.Configuration["Admin:Email"] ?? throw new InvalidOperationException("Email not configured.");

                string adminPassword = app.Configuration["Admin:Password"] ?? throw new InvalidOperationException("Password not configured.");


                IdentitySeeder.SeedRolesAsync(services, adminEmail, adminPassword).Wait();
                DbSeeder.SeedDataAsync(context).Wait();
            }

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }
            app.UseStatusCodePagesWithReExecute("/Error/StatusCode", "?code={0}");

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();
            app.MapControllerRoute(name: "areas", pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
            app.MapRazorPages();

            app.Run();
        }
    }
}
