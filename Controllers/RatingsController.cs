using Microsoft.AspNetCore.Mvc;
using GFY_GymForYou.Models;

using System.Threading.Tasks;
using System.Linq;
using System.ComponentModel.DataAnnotations;

public class RatingsController : Controller
{
    private readonly GymForYouDbContext _context;

    public RatingsController(GymForYouDbContext context)
    {
        _context = context;
    }

    // Hiển thị form đánh giá (có thể dùng partial view hoặc view riêng)
    [HttpGet]
    public IActionResult Create(int trainerPTId)
    {
        ViewBag.Message = "";
        ViewBag.MessageType = "";

        var token = HttpContext.Session.GetString("JWTToken");
        var userJson = HttpContext.Session.GetString("UserInfo");

        if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
        {
            return RedirectToAction("Login", "Authentication");
        }
        var model = new RatingCreateViewModel
        {
            TrainerPTID = trainerPTId,
            StarRating = 5 // default
        };
        return View(model);
    }

    // Xử lý submit form đánh giá
    [HttpPost]
    public async Task<IActionResult> Create(RatingCreateViewModel model)
    {
        ViewBag.Message = "";
        ViewBag.MessageType = "";

        var token = HttpContext.Session.GetString("JWTToken");
        var userJson = HttpContext.Session.GetString("UserInfo");

        if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
        {
            return RedirectToAction("Login", "Authentication");
        }
        if (!ModelState.IsValid)
            return View(model);

        // Giả sử CustomerAccountID lấy từ session hoặc User.Identity (ví dụ tạm lấy 2)
        int customerId = 2;

        // Kiểm tra trainer tồn tại
        var trainer = _context.TrainersPT.FirstOrDefault(t => t.ID == model.TrainerPTID);
        if (trainer == null)
        {
            ModelState.AddModelError("", "Trainer not found");
            return View(model);
        }

        var rating = new Rating
        {
            TrainerPTID = model.TrainerPTID,
            CustomerAccountID = customerId,
            StarRating = model.StarRating,
            RatingDate = DateTime.Now
        };

        _context.Ratings.Add(rating);
        await _context.SaveChangesAsync();

        // Redirect về trang trainer hoặc trang khác
        return RedirectToAction("Details", "TrainerPT", new { id = model.TrainerPTID });
    }
}

public class RatingCreateViewModel
{
    [Required]
    public int TrainerPTID { get; set; }

    [Range(1, 5)]
    public int StarRating { get; set; }
}
