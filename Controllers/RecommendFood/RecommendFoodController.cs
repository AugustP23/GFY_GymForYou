using Microsoft.AspNetCore.Mvc;

namespace GFY_GymForYou.Controllers.RecommendFood
{
    public class RecommendFoodController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
