using Microsoft.EntityFrameworkCore;
using WebProject.Data.Models;
using WebProject.Data.Enums;
using WebProject.ViewModels;

namespace WebProject.Services
{
    public class ItemHelperService
    {
        private readonly WebProjectDbContext dbContext;
        public ItemHelperService(WebProjectDbContext context)
        {
            this.dbContext = context;
        }

        
        public List<InventoryItemViewModel> GetInventory(Player player)
        {
            List<InventoryItemViewModel> inventory = new();

            foreach (ItemTypeEnums itemEnum in Enum.GetValues<ItemTypeEnums>())
            {
                InventoryItemViewModel? itemToAdd = dbContext.PlayersItems
                .Where(pi => pi.PlayerId == player.Id && pi.Item.ItemType == itemEnum)
                .OrderByDescending(pi => (
                 (pi.Item.PrimaryStat + pi.Item.SecondaryStat) * (pi.Item.StatGrowth * pi.CurrentLevel + 1.0)// ex stat growth 10% per lvl, 30% at 3 + 1 = 1.3 by total stats
                 ))
                .Select(pi => new InventoryItemViewModel
                {
                    Name = pi.Item.ItemName,
                    CurrentLevel = pi.CurrentLevel,
                    PrimaryStat = pi.Item.PrimaryStat * (pi.Item.StatGrowth * pi.CurrentLevel + 1.0),
                    SecondaryStat = pi.Item.SecondaryStat * (pi.Item.StatGrowth * pi.CurrentLevel + 1.0),
                    PrimaryStatType = pi.Item.PrimaryStatType,
                    SecondaryStatType = pi.Item.SecondaryStatType

                })
                .FirstOrDefault();
                
                

                if(itemToAdd == null)
                {
                    continue;
                }
                else
                {
                    inventory.Add(itemToAdd);
                }
                
            }
        
                



            return inventory;
        }
        public Item GetItemById(int itemId)
        {
            Item item = dbContext.Items.FirstOrDefault(i => i.Id == itemId);
            return item;
        }

        
    }
}
