

using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using WebProject.Data.Models;

namespace WebProject.Data.DataSeeding
{
    public class IdentitySeeder
    {
        public static async Task SeedRolesAsync(IServiceProvider services, string adminEmail, string adminPassword)
        {
            RoleManager<IdentityRole> roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            UserManager<ApplicationUser> userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            
            string[] roles = { "Administrator", "User" };

            foreach (string role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            if(await userManager.FindByEmailAsync(adminEmail) == null)
            {
                ApplicationUser adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    
                };
                IdentityResult result = await userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Administrator");
                }
            }
        }

    }
}
