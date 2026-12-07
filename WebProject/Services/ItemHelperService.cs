using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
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

        public UpgradesListViewModel GetUpgrades(Player player )
        {

            var upgrades = dbContext.PlayersStatUpgrades
                .Include(psu => psu.StatUpgrade)
                .Where(psu => psu.PlayerId == player.Id)
                .ToList();

            UpgradesListViewModel result = new()
            {
                Upgrades = new List<ViewUpgradeViewModel> ()
            }
                ;
            foreach (PlayersStatUpgrades upg in upgrades)
            {
                ViewUpgradeViewModel entry = new()
                {
                    Id = upg.StatUpgradeId,
                    Name = upg.StatUpgrade.Name,
                    MaxLevel = upg.StatUpgrade.MaxLevel,
                    CurrentLevel = upg.CurrentLevel,
                    StatusToUpdate = upg.StatUpgrade.StatusToUpdate,
                    BaseCost = upg.StatUpgrade.BaseCost,
                    CostGrowth = upg.StatUpgrade.CostGrowth,
                    StatGrowth = upg.StatUpgrade.UpgradeValue,
                    StatFinalValue = (upg.CurrentLevel * upg.StatUpgrade.UpgradeValue) - 1,

                };
                result.Upgrades.Add(entry);
            }

            return result;
            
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
            var upgrades = GetUpgrades(player);

            foreach (var upg in upgrades.Upgrades)
            {
                switch (upg.StatusToUpdate)
                {
                    case StatEnums.Hitpoints:
                        baseHealthIncrease += upg.StatFinalValue;
                        break;
                    case StatEnums.BaseDamage:
                        baseDamageIncrease += upg.StatFinalValue;
                        break;
                    case StatEnums.Strength:
                        baseStrengthIncrease += upg.StatFinalValue;
                        break;
                    case StatEnums.DamageReduction:
                        baseDamageReductionIncrease += upg.StatFinalValue;
                        break;
                    default:
                        break;  
                }
            }


            foreach (InventoryItemViewModel item in inventory.Inventory)
            {
                switch (item.PrimaryStatType)
                {
                    case StatEnums.Hitpoints:
                        baseHealthIncrease += item.ItemPrimaryStat;
                        break;
                    case StatEnums.BaseDamage:
                        baseDamageIncrease += item.ItemPrimaryStat;
                        break;
                    case StatEnums.Strength:
                        baseStrengthIncrease += item.ItemPrimaryStat;
                        break;
                    case StatEnums.DamageReduction:
                        baseDamageReductionIncrease += item.ItemPrimaryStat;
                        break;
                    default:
                        break;
                }
                switch (item.SecondaryStatType)
                {
                    case StatEnums.Hitpoints:
                        baseHealthIncrease += item.ItemSecondaryStat;
                        break;
                    case StatEnums.BaseDamage:
                        baseDamageIncrease += item.ItemSecondaryStat;
                        break;
                    case StatEnums.Strength:
                        baseStrengthIncrease += item.ItemSecondaryStat;
                        break;
                    case StatEnums.DamageReduction:
                        baseDamageReductionIncrease += item.ItemSecondaryStat;
                        break;
                    default:
                        break;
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
