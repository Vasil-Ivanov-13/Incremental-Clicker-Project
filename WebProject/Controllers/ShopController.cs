using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebProject.Services.Interfaces;
using WebProject.ViewModels;
namespace WebProject.Controllers
{
    public class ShopController : BaseController
    {
        private readonly IShopService shopService;
        private readonly IPlayerService playerService;
        public ShopController(IShopService shopService, IPlayerService playerService )
        {
            this.shopService = shopService;
            this.playerService = playerService;
        }
        public IActionResult Index()
        {
            return View();
        }
     
        [Authorize]
        [HttpGet]
        public IActionResult CraftWeapon()
        {
            if (!playerService.UserHasCharacter(UserId))
            {
                return RedirectToAction("Index");
            }

            return View(new CraftWeaponViewModel());
        }
        [Authorize]
        [HttpPost]
        public IActionResult CraftWeapon(CraftWeaponViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (!shopService.CraftWeapon(UserId, model))
            {
                ModelState.AddModelError(string.Empty, "Not enough gold, or you already have a weapon.");
                return View(model);
            }

            TempData["Success"] = "Weapon crafted!";
            return RedirectToAction("PlayerDetails", "Player");
        }
        [Authorize]
        [HttpGet]
        public IActionResult CraftArmour()
        {
            if (!playerService.UserHasCharacter(UserId))
            {
                return RedirectToAction("Index");
            }

            return View(new CraftArmourViewModel());
        }
        [Authorize]
        [HttpPost]
        public IActionResult CraftArmour(CraftArmourViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (!shopService.CraftArmour(UserId, model))
            {
                ModelState.AddModelError(string.Empty, "Not enough gold, or you already have armor.");
                return View(model);
            }

            TempData["Success"] = "Armour crafted!";
            return RedirectToAction("PlayerDetails","Player");
        }
        [Authorize]
        [HttpPost]
        public IActionResult UpgradeDamage()
        {
            if (!shopService.BuyDamageUpgrade(UserId))
            {
                TempData["Error"] = "Not enough gold.";
            }
            
            return RedirectToAction("Index");
        }
        [Authorize]
        [HttpPost]
        public IActionResult UpgradeHealth()
        {
            if (!shopService.BuyHealthUpgrade(UserId))
            {
                TempData["Error"] = "Not enough gold.";
            }

            return RedirectToAction("Index");
        }
        [Authorize]
        [HttpPost]
        public IActionResult RemoveWeapon()
        {
            if (shopService.RemoveWeapon(UserId))
            {
                TempData["Success"] = "Weapon removed.";
            }

            return RedirectToAction("CraftWeapon");
        }

        [Authorize]
        [HttpPost]
        public IActionResult RemoveArmour()
        {
            if (shopService.RemoveArmour(UserId))
            {
                TempData["Success"] = "Armour removed.";
            }

            return RedirectToAction("CraftArmour");
        }


    }
}
