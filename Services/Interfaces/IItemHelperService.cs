using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModels.Shop;
using ViewModels.Upgrades;
using WebProject.Data.Models;
using WebProject.ViewModels;

namespace WebProject.Services.Interfaces
{
    public interface IItemHelperService
    {
        UpgradesListViewModel GetUpgrades(Player player);
        InventoryViewModel GetInventory(Player player);
        ShowPlayerViewModel GetEquippedPlayerStats(Player player);
        ShopItemViewModel GetItemById(Player player, int itemId);
        ViewUpgradeViewModel GetPlayerUpgradeById(Player player, int upgradeId);


    }
}
