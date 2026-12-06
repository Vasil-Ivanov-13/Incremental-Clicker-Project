using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebProject.Data.Enums;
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
        public IActionResult ViewShop(ItemTypeEnums itemType)
        {
            if (!playerService.UserHasCharacter(UserId))
            {
                return RedirectToAction("CreatePlayer", "Player");
            }
            var model = shopService.ViewShop(UserId, itemType);
            return View(model);
        }

        [Authorize]
        [HttpPost]
        public IActionResult BuyItem(int itemId)
        {
            if (!playerService.UserHasCharacter(UserId))
            {
                return RedirectToAction("CreatePlayer", "Player");
            }
            return View();

        }



    }
}
