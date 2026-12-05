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
            if (!playerService.UserHasCharacter(UserId))
            {
                return RedirectToAction("CreatePlayer", "Player");
            }
            return View();
        }

        [Authorize]
        [HttpPost]
        
        public IActionResult Combat()
        {

            
          
            if (!playerService.UserHasCharacter(UserId))
            {
                return RedirectToAction("CreatePlayer", "Player");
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
