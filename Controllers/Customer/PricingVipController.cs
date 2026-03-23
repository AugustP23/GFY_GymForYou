using Microsoft.AspNetCore.Mvc;

namespace GFY_GymForYou.Controllers.Customer
{
    public class PricingVipController : Controller
    {
        public IActionResult PricingVip()
        {
            return View("~/Views/Home/PricingVip.cshtml");
        }
    }
}
