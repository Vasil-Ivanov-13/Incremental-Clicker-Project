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
            Item? item = dbContext.Items.Find(itemId);
            if (item == null)
            {
                result = BuyItemErrorList.ItemNotFound;
            }
            else if (player.Gold < item.BaseCost)
            {
                result = BuyItemErrorList.NotEnoughGold;
            }
            else if(dbContext.PlayersItems.Any(pi => pi.PlayerId == player.Id && pi.ItemId == item.Id))
            {
                result = BuyItemErrorList.ItemAlreadyOwned;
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
            if (upgrade == null)
            {
                result = BuyUpgradeResult.UpgradeNotFound;
            }
            else if (player.Gold < upgrade.CurrentCost)
            {
                result = BuyUpgradeResult.NotEnoughGold;
            }
            else if(upgrade.MaxLevel == upgrade.CurrentLevel)
            {
                result = BuyUpgradeResult.MaxLevelReached;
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
                    PrimaryStat = i.Item.PrimaryStat + (i.Item.StatGrowth * (i.CurrentLevel - 1)),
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

        public UpgradeItemResult UpgradeItem(string userId, int itemId)
        {
            UpgradeItemResult result = UpgradeItemResult.Success;
            Player player = playerService.GetPlayer(userId);
            var item = itemHelper.GetItemById(player, itemId);
            if (item == null)
            {
                result = UpgradeItemResult.ItemNotFound;
            }
            else if (player.Gold < item.CurrentCost)
            {
                result = UpgradeItemResult.NotEnoughGold;
            }
            else if (item.MaxLevel <= item.CurrentLevel)
            {
                result = UpgradeItemResult.MaxLevelReached;
            }
            else
            {
                player.Gold -= item.CurrentCost;
                dbContext.PlayersItems.First(pi => pi.PlayerId == player.Id && pi.ItemId == itemId).CurrentLevel++;

                dbContext.SaveChanges();
            }

            return result;
        }
    }
}
