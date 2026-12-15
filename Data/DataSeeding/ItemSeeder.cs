namespace WebProject.Data.DataSeeding;

using System.Text.Json;
using System.Text.Json.Serialization;
using WebProject.Data.Models;

public class ItemSeeder 
    {
        public static async Task SeedItemsAsync(WebProjectDbContext context)
        {
        var options = new JsonSerializerOptions { };
        options.Converters.Add(new JsonStringEnumConverter());
        var path = Path.Combine(AppContext.BaseDirectory, "DataSeeding", "SeedData", "items.json");
        if (!context.Items.Any())
            {
            
            
                var itemsJson = File.ReadAllText(path);
                var items = System.Text.Json.JsonSerializer.Deserialize<List<Item>>(itemsJson, options);
                if (items != null)
                {
                    context.Items.AddRange(items);
                    await context.SaveChangesAsync();
                }
            }
        }
    }

