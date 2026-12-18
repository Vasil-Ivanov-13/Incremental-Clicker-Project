using Data.Enums;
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
        //  bool BuyDamageUpgrade(string userId);
        //  bool BuyHealthUpgrade(string userId);
        //  bool CraftWeapon(string userId, CraftWeaponViewModel model);
        //  bool CraftArmour(string userId, CraftArmourViewModel model);
        //  bool RemoveWeapon(string userId);
        // bool RemoveArmour(string userId);
        //  bool RenameWeapon(string userId, string itemRename);
        // bool RenameArmour(string userId, string itemRename);
    }
}
