using Microsoft.AspNetCore.Mvc;

namespace GFY_GymForYou.Controllers.Error
{
    public class ErrorController : Controller
    {
        public IActionResult ErrorPage()
        {
            return View("~/Views/Error/ErrorPage.cshtml");
        }
    }
}
