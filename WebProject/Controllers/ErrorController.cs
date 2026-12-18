using Microsoft.AspNetCore.Mvc;

namespace WebProject.Controllers
{
    public class ErrorController : Controller
    {
        [Route("Error/StatusCode")]
        public IActionResult StatusCode(int code)
        {
            Response.StatusCode = code;

            return code switch
            {
                404 => View("NotFound"),
                400 => View("BadRequest"),
                _ => View("ServerError")
            };
        }

        [Route("Error/ServerError")]
        public IActionResult ServerError()
        {
            Response.StatusCode = 500;
            return View();
        }
    }
}
