using Data.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViewModels.Shop;
using WebProject.Data.Enums;
using WebProject.Data.Models;
using WebProject.Services;
using WebProject.Services.Interfaces;
using WebProject.ViewModels;
namespace WebProject.Controllers
{
    public class ShopController : BaseController
    {
        private readonly IShopService shopService;
        private readonly IPlayerService playerService;
        public ShopController(IShopService shopService, IPlayerService playerService)
        {
            this.shopService = shopService;
            this.playerService = playerService;
        }
        [Authorize]
        [HttpGet]
        public IActionResult Index()
        {
            if (!playerService.UserHasCharacter(UserId))
            {
                return RedirectToAction("CreatePlayer", "Player");
            }
            PlayerGoldViewModel model = new PlayerGoldViewModel { Gold = playerService.GetPlayer(UserId).Gold };
            return View(model);
        }
        [Authorize]
        [HttpGet]
        public IActionResult ViewShop(ItemTypeEnums type, int page = 1)
        {
            if (!playerService.UserHasCharacter(UserId))
            {
                return RedirectToAction("CreatePlayer", "Player");
            }
            var model = shopService.ViewShop(UserId, type, page, PageSize);
            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        
        public IActionResult BuyItem(int itemId, ItemTypeEnums type, int page = 1)
        {
            if (!playerService.UserHasCharacter(UserId))
            {
                return RedirectToAction("CreatePlayer", "Player");
            }
            BuyItemErrorList result = shopService.BuyItem(UserId, itemId);
            switch (result)
            {
                case BuyItemErrorList.Success:
                    TempData["SuccessMessage"] = "Item purchased successfully!";
                    break;
                case BuyItemErrorList.NotEnoughGold:
                    TempData["ErrorMessage"] = "Not enough gold.";
                    break;
                case BuyItemErrorList.ItemNotFound:
                    TempData["ErrorMessage"] = "Item not found.";   
                    break;
                case BuyItemErrorList.ItemAlreadyOwned:
                    TempData["ErrorMessage"] = "Item already owned.";
                    break;
                default:
                    break;
            }
            return RedirectToAction("ViewShop", new { type, page });

        }

        [Authorize]
        [HttpGet]
        public IActionResult ItemUpgrades(string? search, ItemTypeEnums? type, int page = 1)
        {
            if (!playerService.UserHasCharacter(UserId))
            {
                return RedirectToAction("CreatePlayer", "Player");
            }

            ShopViewModel model = shopService.GetOwnedItems(UserId, page, PageSize, search, type);
            
            return View(model);
        }
        [Authorize]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult ItemUpgrades(int itemId, string? search, ItemTypeEnums? type, int page = 1)
        {
            UpgradeItemResult result = shopService.UpgradeItem(UserId, itemId);
            switch (result)
            {
                case UpgradeItemResult.Success:
                    TempData["SuccessMessage"] = "Item Upgraded successfully!";
                    break;
                case UpgradeItemResult.NotEnoughGold:
                    TempData["ErrorMessage"] = "Not enough gold.";
                    break;
                case UpgradeItemResult.ItemNotFound:
                    TempData["ErrorMessage"] = "Item not found.";
                    break;
                case UpgradeItemResult.MaxLevelReached:
                    TempData["ErrorMessage"] = "Item already maxed out.";
                    break;
                default:
                    break;
            }
            

            ShopViewModel model = shopService.GetOwnedItems(UserId, page, PageSize, search, type);

            return View(model);
        }
    }
}
