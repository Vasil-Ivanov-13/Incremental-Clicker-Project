using System.Text.Json;
using System.Text.Json.Serialization;
using WebProject.Data.Models;

namespace WebProject.Data.DataSeeding
{
    public class UpgradeSeeder
    {
        public static async Task SeedUpgradesAsync(WebProjectDbContext context)
        {
            var path = Path.Combine(AppContext.BaseDirectory, "DataSeeding", "SeedData", "Upgrades.json");
            var options = new JsonSerializerOptions { };
            options.Converters.Add(new JsonStringEnumConverter());
            if (!context.Upgrades.Any())
            {
                var itemsJson = File.ReadAllText(path);
                var items = System.Text.Json.JsonSerializer.Deserialize<List<StatUpgrade>>(itemsJson, options);
                if (items != null)
                {
                    context.Upgrades.AddRange(items);
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}
