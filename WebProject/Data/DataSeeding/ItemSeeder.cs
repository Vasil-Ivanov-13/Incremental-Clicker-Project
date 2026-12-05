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
        
        if (!context.Items.Any())
            {
            
            
                var itemsJson = File.ReadAllText("Data/DataSeeding/SeedData/Items.json");
                var items = System.Text.Json.JsonSerializer.Deserialize<List<Item>>(itemsJson, options);
                if (items != null)
                {
                    context.Items.AddRange(items);
                    await context.SaveChangesAsync();
                }
            }
        }
    }

