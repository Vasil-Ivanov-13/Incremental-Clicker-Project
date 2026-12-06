using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.EntityFrameworkCore;
using WebProject.Data.Enums;
using WebProject.Data.Models;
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

        
        public InventoryViewModel GetInventory(Player player)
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
                    ItemType = pi.Item.ItemType,
                    ItemPrimaryStat = pi.Item.PrimaryStat + (pi.Item.StatGrowth * (pi.CurrentLevel - 1)),
                    ItemSecondaryStat = pi.Item.SecondaryStat + (pi.Item.StatGrowth * (pi.CurrentLevel - 1)),
                    CurrentLevel = pi.CurrentLevel,
                    MaxLevel = pi.Item.MaxLevel,
                    PrimaryStatType = pi.Item.PrimaryStatType,
                    SecondaryStatType = pi.Item.SecondaryStatType,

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

            InventoryViewModel inventoryViewModel = new InventoryViewModel
            {
                Inventory = inventory
            };



            return inventoryViewModel;
        }

        public ShowPlayerViewModel GetEquippedPlayerStats(Player player)
        {
            int baseDamageIncrease = 0;
            int baseHealthIncrease = 0;
            int baseStrengthIncrease = 0;
            int baseDamageReductionIncrease = 0;
            var inventory = GetInventory(player);



            foreach (InventoryItemViewModel item in inventory.Inventory)
            {
                if (item.PrimaryStatType == Data.Enums.StatEnums.BaseDamage)
                {
                    baseDamageIncrease += item.ItemPrimaryStat;
                }
                else if (item.PrimaryStatType == Data.Enums.StatEnums.Hitpoints)
                {
                    baseHealthIncrease += item.ItemPrimaryStat;
                }
                else if (item.PrimaryStatType == Data.Enums.StatEnums.Strength)
                {
                    baseStrengthIncrease += item.ItemPrimaryStat;
                }
                else if (item.PrimaryStatType == Data.Enums.StatEnums.DamageReduction)
                {
                    baseDamageReductionIncrease += item.ItemPrimaryStat;
                }

                if (item.SecondaryStatType == Data.Enums.StatEnums.BaseDamage)
                {
                    baseDamageIncrease += item.ItemSecondaryStat;
                }
                else if (item.SecondaryStatType == Data.Enums.StatEnums.Hitpoints)
                {
                    baseHealthIncrease += item.ItemSecondaryStat;
                }
                else if (item.SecondaryStatType == Data.Enums.StatEnums.Strength)
                {
                    baseStrengthIncrease += item.ItemSecondaryStat;
                }
                else if (item.SecondaryStatType == Data.Enums.StatEnums.DamageReduction)
                {
                    baseDamageReductionIncrease += item.ItemSecondaryStat;
                }
            }

            ShowPlayerViewModel equippedPlayer = new ShowPlayerViewModel
            {
                Name = player.Name,
                CharacterClass = player.CharacterType,
                Health = player.Hitpoints + baseHealthIncrease,
                Strength = player.Strength + baseStrengthIncrease,
                BaseDamage = player.BaseDamage + baseDamageIncrease,
                DamageReduction = player.DamageReduction + baseDamageReductionIncrease,
                Level = player.Level,
                Experience = player.Experience,
                Gold = player.Gold, 
            };

            return equippedPlayer;
        }
            
        public Item GetItemById(int itemId)
        {
            Item item = dbContext.Items.FirstOrDefault(i => i.Id == itemId);
            return item;
        }

        
    }
}
