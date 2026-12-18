using Data.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViewModels.Upgrades;
using WebProject.Services.Interfaces;

namespace WebProject.Controllers
{
    public class UpgradeController : BaseController
    {
        private readonly IShopService shopService;
        private readonly IPlayerService playerService;
        public UpgradeController(IShopService shopService, IPlayerService playerService)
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
                TempData["ErrorMessage"] = "You need to create a character first!";
                return RedirectToAction("CreatePlayer", "Player");
            }
            UpgradesListViewModel model = shopService.ViewUpgrades(UserId);
            return View(model);
        }
        [Authorize]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Index(int upgradeId)
        {
            if (!playerService.UserHasCharacter(UserId))
            {
                TempData["ErrorMessage"] = "You need to create a character first!";
                return RedirectToAction("CreatePlayer", "Player");
            }
            var result = shopService.BuyUpgrade(UserId, upgradeId);
            switch (result)
            {
                case BuyUpgradeResult.Success:
                    TempData["SuccessMessage"] = "Upgrade purchased!";
                    break;
                case BuyUpgradeResult.MaxLevelReached:
                    TempData["ErrorMessage"] = "This upgrade is already at its maximum level.";
                    break;
                case BuyUpgradeResult.NotEnoughGold:
                    TempData["ErrorMessage"] = "Not enough gold.";
                    break;
                
                case BuyUpgradeResult.UpgradeNotFound:
                    TempData["ErrorMessage"] = "Upgrade not found.";
                    break;
            }
            UpgradesListViewModel model = shopService.ViewUpgrades(UserId);
            return View(model);
        }

    }
}
