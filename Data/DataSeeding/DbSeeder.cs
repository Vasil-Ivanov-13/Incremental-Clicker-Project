using Microsoft.EntityFrameworkCore.Infrastructure;
using WebProject.Data.Models;

namespace WebProject.Data.DataSeeding
{
    public class DbSeeder
    {
        public static async Task SeedDataAsync(WebProjectDbContext context)
        {
            
            
            await ItemSeeder.SeedItemsAsync(context);
            await UpgradeSeeder.SeedUpgradesAsync(context);
        }
    }
}
