using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebProject.Services.Interfaces;


namespace WebProject.Controllers
{
    public class GameScreenController : BaseController
    {
        private readonly ICombatService combat;
        private readonly IPlayerService playerService;

        public GameScreenController(ICombatService combat, IPlayerService playerService)
        {
            this.combat = combat;
            this.playerService = playerService;
        }
        [Authorize]
        public IActionResult Index()
        {
            
            return View();
        }

        [Authorize]
        [HttpPost]
        //TODO see if get is the right method for this, maybe post is better.
        public IActionResult Combat()
        {

            
          
            if (!playerService.UserHasCharacter(UserId))
            {
                return RedirectToAction("CreatePlayer", "PlayerController");
            }
            List<string> combatLog = combat.CombatLoop(UserId);

            return View(combatLog);
        }

        public IActionResult CombatInstance()
        {




            return View();
        }

    }
}
