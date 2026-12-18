using Data.Enums;
using ViewModels.Shop;
using ViewModels.Upgrades;
using WebProject.Data.Enums;
using WebProject.Data.Models;
using WebProject.ViewModels;

namespace WebProject.Services.Interfaces
{
    public interface IShopService
    {
         ShopViewModel ViewShop(string userId, ItemTypeEnums itemType, int page, int pageSize);
         UpgradesListViewModel ViewUpgrades(string userId);
         BuyItemErrorList BuyItem(string userId, int itemId);
         BuyUpgradeResult BuyUpgrade(string userId, int upgradeId);
         ShopViewModel GetOwnedItems(string userId, int page, int pageSize, string? searchName, ItemTypeEnums? filterType);

         UpgradeItemResult UpgradeItem(string userId, int itemId);




    }
}
