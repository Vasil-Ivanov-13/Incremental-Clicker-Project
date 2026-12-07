using Microsoft.AspNetCore.Mvc;
using WebProject.Data.Enums;
using WebProject.Services;
using WebProject.Services.Interfaces;
using WebProject.ViewModels;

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
        public IActionResult Index()
        {
            if (!playerService.UserHasCharacter(UserId))
            {
                TempData["ErrorMessage"] = "You need to create a character first!";
                return RedirectToAction("CreatePlayer", "Player");
            }
            PlayerGoldViewModel model = new PlayerGoldViewModel { Gold = playerService.GetPlayer(UserId).Gold };
            return View(model);
        }

        public IActionResult UpgradesView(StatEnums upgradeType)
        {
            if (!playerService.UserHasCharacter(UserId))
            {
                TempData["ErrorMessage"] = "You need to create a character first!";
                return RedirectToAction("CreatePlayer", "Player");
            }


            return View();
        }
    }
}
