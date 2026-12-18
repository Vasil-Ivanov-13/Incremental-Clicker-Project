using Data.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Drawing.Printing;
using System.Numerics;
using ViewModels.Shop;
using ViewModels.Upgrades;
using WebProject.Data.Enums;
using WebProject.Data.Models;
using WebProject.Services.Interfaces;
using WebProject.ViewModels;
using static WebProject.Common.EntityValidations;
namespace WebProject.Services
{
    public class ShopService : IShopService
    {

        private readonly WebProjectDbContext dbContext;
        private readonly ItemHelperService itemHelper;

        private readonly PlayerService playerService;
        public ShopService(WebProjectDbContext context)
        {
            this.dbContext = context;
            this.itemHelper = new ItemHelperService(context);
            this.playerService = new PlayerService(context);
        }
        
        public BuyItemErrorList BuyItem(string userId, int itemId)
        {
            BuyItemErrorList result = BuyItemErrorList.Success;
            Player player = playerService.GetPlayer(userId);
            Item item = itemHelper.GetItemById(itemId);
            if(player.Gold < item.BaseCost)
            {
                result = BuyItemErrorList.NotEnoughGold;
            }
            else if(dbContext.PlayersItems.Any(pi => pi.PlayerId == player.Id && pi.ItemId == item.Id))
            {
                result = BuyItemErrorList.ItemAlreadyOwned;
            }
            else if(item == null)
            {
                result = BuyItemErrorList.ItemNotFound;
            }
            else
            {
                player.Gold -= item.BaseCost;
                PlayersItems playerItem = new()
                {
                    PlayerId = player.Id,
                    ItemId = item.Id,
                    CurrentLevel = 1
                };
                dbContext.PlayersItems.Add(playerItem);
                dbContext.SaveChanges();
            }

            return result;
        }

        public ShopViewModel ViewShop(string userId, ItemTypeEnums type,int page, int pageSize)
        {
            Player player = playerService.GetPlayer(userId);
            var ownedItems = dbContext.PlayersItems
                .Include(pi => pi.Item)
                .Where(pi => pi.PlayerId == player.Id && pi.Item.ItemType == type)
                .Select(pi => pi.ItemId)
                .ToList();

            var query = dbContext.Items
                .Where(i => i.ItemType == type && !ownedItems.Contains(i.Id));

            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            page = Math.Clamp(page, 1, Math.Max(totalPages, 1));

            List<ShopItemViewModel> unownedItems = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(i => new ShopItemViewModel
                {
                    Id = i.Id,
                    Name = i.ItemName,
                    BaseCost = i.BaseCost,
                    PrimaryStat = i.PrimaryStat,
                    PrimaryStatType = i.PrimaryStatType,
                    SecondaryStat = i.SecondaryStat,
                    SecondaryStatType = i.SecondaryStatType,
                    Type = i.ItemType
                })
                .ToList();

            ShopViewModel model = new(unownedItems, type, page, pageSize, totalPages)
            {
              
                Gold = player.Gold,
                

            };

            return model;
           
        }

        public UpgradesListViewModel ViewUpgrades(string userId)
        {
            Player player = playerService.GetPlayer(userId);
            UpgradesListViewModel upgrades = itemHelper.GetUpgrades(player);
            return upgrades;
        }

        public BuyUpgradeResult BuyUpgrade(string userId, int upgradeId)
        {
            BuyUpgradeResult result = BuyUpgradeResult.Success;
            Player player = playerService.GetPlayer(userId);
            var upgrade = itemHelper.GetPlayerUpgradeById(player, upgradeId);
            if (player.Gold < upgrade.CurrentCost)
            {
                result = BuyUpgradeResult.NotEnoughGold;
            }
            else if (upgrade == null)
            {
                result = BuyUpgradeResult.UpgradeNotFound;
            }
            else if(upgrade.MaxLevel == upgrade.CurrentLevel)
            {
                result = BuyUpgradeResult.MaxLevelReached;
            }
            else if(upgrade == null)
            {
                result = BuyUpgradeResult.UpgradeNotFound;
            }
            else
            {
                player.Gold -= upgrade.CurrentCost;
                dbContext.PlayersStatUpgrades.First(p => p.PlayerId == player.Id && p.StatUpgradeId == upgradeId).CurrentLevel++;

                dbContext.SaveChanges();
            }

            return result;
        }

        public ShopViewModel GetOwnedItems(string userId, int page, int pageSize, string? searchName, ItemTypeEnums? filterType)
        {
            Player player = playerService.GetPlayer(userId);
            List<PlayersItems> ownedItems = new();
            if(filterType != null && Enum.IsDefined(filterType.Value) && !string.IsNullOrEmpty(searchName))
            {
                ownedItems = dbContext.PlayersItems
                .Include(pi => pi.Item)
                .Where(pi => pi.PlayerId == player.Id && pi.Item.ItemType == filterType && pi.Item.ItemName.Contains(searchName))
                .ToList();
            }
            else if (filterType != null && Enum.IsDefined(filterType.Value))
            {
                ownedItems = dbContext.PlayersItems
                .Include(pi => pi.Item)
                .Where(pi => pi.PlayerId == player.Id && pi.Item.ItemType == filterType)
                .ToList();
            }
            else if(!string.IsNullOrEmpty(searchName))
            {
                ownedItems = dbContext.PlayersItems
                .Include(pi => pi.Item)
                .Where(pi => pi.PlayerId == player.Id && pi.Item.ItemName.Contains(searchName))
                .ToList();
            }
            else
            {
                ownedItems = dbContext.PlayersItems
               .Include(pi => pi.Item)
               .Where(pi => pi.PlayerId == player.Id)
               .ToList();
            }
           

            
               

            int totalItems = ownedItems.Count;
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            page = Math.Clamp(page, 1, Math.Max(totalPages, 1));

            List<ShopItemViewModel> shop = ownedItems
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(i => new ShopItemViewModel
                {
                    Id = i.Item.Id,
                    Name = i.Item.ItemName,
                    BaseCost = i.Item.BaseCost,
                    CurrentCost = i.Item.BaseCost + (i.Item.StatGrowth * (i.CurrentLevel )),
                    CurrentLevel = i.CurrentLevel,
                    MaxLevel = i.Item.MaxLevel,
                    PrimaryStat = i.Item.PrimaryStat,
                    PrimaryStatType = i.Item.PrimaryStatType,
                    SecondaryStat = i.Item.SecondaryStat,
                    SecondaryStatType = i.Item.SecondaryStatType,
                    Type = i.Item.ItemType
                })
                .ToList();
            ShopViewModel model = new(shop, page, pageSize, totalPages)
            {

                Gold = player.Gold,
                FilterType = filterType,
                SearchName = searchName

            };

            return model;

        }

        //TODO make methods for purchasing items and upgrades and upgrading them.
        // public bool BuyDamageUpgrade(string userId)
        // {
        //     Player currentPlayer = dbContext.Players.First(p => p.UserId == userId);
        //
        //     if(currentPlayer.Gold < DamageCost)
        //     {
        //         return false;
        //     }
        //     else 
        //     {
        //         currentPlayer.Gold -= DamageCost;
        //         currentPlayer.Strength += StrengthIncrement;
        //         dbContext.SaveChanges();
        //         return true;
        //     }
        //     
        //     
        //
        // }
        //
        // public bool BuyHealthUpgrade(string userId)
        // {
        //     Player currentPlayer = dbContext.Players.First(p => p.UserId == userId);
        //
        //     if (currentPlayer.Gold < HealthCost)
        //     {
        //         return false;
        //     }
        //     else
        //     {
        //         currentPlayer.Gold -= HealthCost;
        //         currentPlayer.Hitpoints += HealthIncrement;
        //         dbContext.SaveChanges();
        //         return true;
        //     }
        //
        // }
        // public bool CraftWeapon(string userId, CraftWeaponViewModel model)
        // {
        //     Player currentPlayer = dbContext.Players.Include(p => p.WeaponItem).First(p => p.UserId == userId);
        //     if (currentPlayer.Gold < WeaponCost || currentPlayer.WeaponItem != null)
        //     {
        //         return false;
        //     }
        //     else
        //     {
        //         int itemDamage = Random.Shared.Next(ItemMinDamage, ItemMaxDamage + 1);
        //         int itemStrength = Random.Shared.Next(ItemStrengthModifierMinValue, ItemStrengthModifierMaxValue + 1);
        //
        //
        //         WeaponItem weapon = new()
        //         {
        //             ItemName = model.ItemName,
        //             PlayerId = currentPlayer.Id,
        //             DamagePoints = itemDamage,
        //             StrengthModifier = itemStrength,
        //             Player = currentPlayer
        //         };
        //         dbContext.WeaponItems.Add(weapon);
        //         currentPlayer.Gold -= WeaponCost;
        //         dbContext.SaveChanges();
        //         return true;
        //     }
        //     
        //
        // }
        // public bool CraftArmour(string userId, CraftArmourViewModel model)
        // {
        //     Player currentPlayer = dbContext.Players.Include(p => p.ArmourItem).First(p => p.UserId == userId);
        //     if (currentPlayer.Gold < ArmourCost || currentPlayer.ArmourItem != null)
        //     {
        //         return false;
        //     }
        //     else
        //     {
        //         int itemHealth = Random.Shared.Next(ItemMinHealth, ItemMaxHealth + 1);
        //
        //         ArmourItem armour = new()
        //         {
        //             ItemName = model.ItemName,
        //             PlayerId = currentPlayer.Id,
        //             HealthPoints = itemHealth,
        //             Player = currentPlayer
        //             
        //         };
        //         dbContext.ArmourItems.Add(armour);
        //         currentPlayer.Gold -= ArmourCost;
        //         dbContext.SaveChanges();
        //         return true;
        //     }
        //
        //
        //
        // }
        //
        // public bool RemoveWeapon(string userId)
        // {
        //
        //     Player currentPlayer = dbContext.Players.Include(p => p.WeaponItem).First(p => p.UserId == userId);
        //     if (currentPlayer.WeaponItem == null)
        //     {
        //         return false;
        //     }
        //     else
        //     {
        //         WeaponItem weapon = currentPlayer.WeaponItem; 
        //         dbContext.WeaponItems.Remove(weapon);
        //         currentPlayer.WeaponItem = null;
        //
        //         dbContext.SaveChanges();
        //         return true;
        //     }
        //     
        // }
        // public bool RemoveArmour(string userId)
        // {
        //     Player currentPlayer = dbContext.Players.Include(p => p.ArmourItem).First(p => p.UserId == userId);
        //     if (currentPlayer.ArmourItem == null)
        //     {
        //         return false;
        //     }
        //     else
        //     {
        //         ArmourItem armour = currentPlayer.ArmourItem;
        //         dbContext.ArmourItems.Remove(armour);
        //         currentPlayer.ArmourItem = null;
        //
        //         dbContext.SaveChanges();
        //         return true;
        //     }
        //
        // }
        // //Not Implemented in controllers and views.
        // public bool RenameWeapon(string userId, string itemRename)
        // {
        //     Player currentPlayer = dbContext.Players.Include(p => p.WeaponItem).First(p => p.UserId == userId);
        //     if (currentPlayer.WeaponItem == null)
        //     {
        //         return false;
        //     }
        //     else
        //     {
        //         WeaponItem weapon = currentPlayer.WeaponItem;
        //         weapon.ItemName = itemRename;
        //         dbContext.SaveChanges();
        //         return true;
        //     }
        // }
        // //Not Implemented in controllers and views.
        // public bool RenameArmour(string userId, string itemRename)
        // {
        //     Player currentPlayer = dbContext.Players.Include(p => p.ArmourItem).First(p => p.UserId == userId);
        //     if (currentPlayer.ArmourItem == null)
        //     {
        //         return false;
        //     }
        //     else
        //     {
        //         ArmourItem armour = currentPlayer.ArmourItem;
        //         armour.ItemName = itemRename;
        //         dbContext.SaveChanges();
        //         return true;
        //     }
    }
}
