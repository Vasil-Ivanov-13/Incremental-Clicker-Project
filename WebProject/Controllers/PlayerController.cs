using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebProject.Services.Interfaces;
using WebProject.ViewModels;

namespace WebProject.Controllers
{
    public class PlayerController : BaseController
    {
        private readonly IPlayerService playerService;
        public PlayerController(IPlayerService playerService)
        {
            this.playerService = playerService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [Authorize]
        [HttpGet]
        public IActionResult CreatePlayer()
        {
            if (playerService.UserHasCharacter(UserId))
            {
                return RedirectToAction("PlayerDetails");
            }

            return View(new CreatePlayerViewModel());
        }

        [Authorize]
        [HttpPost]
        public IActionResult CreatePlayer(CreatePlayerViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            playerService.CreateCharacter(UserId, model);

            return RedirectToAction("PlayerDetails");
        }

        [Authorize]
        [HttpPost]
        public IActionResult RemovePlayer()
        {
            if (playerService.UserHasCharacter(UserId))
            {
                playerService.RemoveCharacter(UserId);
            }
            return RedirectToAction("CreatePlayer");
        }


        [Authorize]
        [HttpGet]
        public IActionResult PlayerDetails()
        {
            if (!playerService.UserHasCharacter(UserId))
            {
                return RedirectToAction("CreatePlayer");
            }

            PlayerStatsViewModel model = playerService.GetStatusPage(UserId);
            return View(model);
        }

        [Authorize]
        [HttpPost]
        public IActionResult RenamePlayer(RenameViewModel model)
            //TODO add validation and get method.
        {
            if (playerService.UserHasCharacter(UserId))
            {
                if (!ModelState.IsValid)
                {
                    TempData["Error"] = "Name must be between 2 and 15 characters.";
                    return RedirectToAction("PlayerDetails");
                }

                playerService.RenameCharacter(UserId, model.NewName);
                TempData["Success"] = "Character renamed.";

                
            }
            return RedirectToAction("PlayerDetails");
        }



    }
}
