using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebProject.Controllers
{
    public abstract class BaseController : Controller
    {
        protected string UserId => 
            User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new InvalidOperationException("No logged in user found.");

        protected int PageSize = 4;



    }
}
