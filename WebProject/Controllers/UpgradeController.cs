using Microsoft.AspNetCore.Mvc;

namespace WebProject.Controllers
{
    public class UpgradeController : BaseController
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
