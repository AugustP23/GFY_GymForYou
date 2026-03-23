using System.Net.Http;
using System.Text.Json;
using GFY_GymForYou.Models.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace GFY_GymForYou.Controllers.BMICalculator
{
    public class BMICalculatorController : Controller
	{
    private readonly HttpClient _httpClient;
    private readonly IWebHostEnvironment _environment;
    private readonly string _apiUrl = "http://localhost:5214/apigateway";

    public BMICalculatorController(HttpClient httpClient, IWebHostEnvironment environment)
    {
        _httpClient = httpClient;
        _environment = environment;
    }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            var accountId = HttpContext.Session.GetString("AccountID") ?? "0";
            ViewBag.AccountId = accountId;

            ViewBag.CartCount = 0;
            try
            {
                var cartRes = await _httpClient.GetAsync($"{_apiUrl}/Cart/GetCartCount/{accountId}");
                if (cartRes.IsSuccessStatusCode)
                {
                    var cartJson = await cartRes.Content.ReadAsStringAsync();
                    var cartApi = JsonSerializer.Deserialize<APIResponse<int>>(cartJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (cartApi?.Code == "1000")
                    {
                        ViewBag.CartCount = cartApi.Result;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi lấy giỏ hàng: " + ex.Message);
            }

            return View(new BMICalculatorDTO());
        }


        [HttpPost]
		public IActionResult Index(BMICalculatorDTO model)
		{
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }

            if (!model.Weight.HasValue || !model.Height.HasValue || model.Weight <= 0 || model.Height <= 0)
			{
				ViewBag.Message = "Please enter valid height and weight.";
				return View(new BMICalculatorDTO());
			}

			
			double weight = model.Weight.Value;
			double height = model.Height.Value;
			double heightM = height / 100;
			double bmi = weight / (heightM * heightM);

			
			string category = bmi switch
			{
				< 18.5 => "Dựa theo BMI của bạn thì bạn đang hơi gầy! Cố gắng ăn uống và nghỉ ngơi hợp lý nhé.",
				>= 18.5 and < 25 => "Tuyệt vời, bạn có một chỉ số BMI hoàn hảo!",
				>= 25 and < 30 => "Bạn có vẻ hơi mũm mĩm một chút, hãy cân bằng chế độ ăn và vận động.",
				_ => "Chỉ số BMI khá cao, bạn nên xem xét chế độ sinh hoạt để cải thiện sức khỏe."
			};

			


			ViewBag.BMI = bmi.ToString("0.00");
			ViewBag.Category = category;

			return View(model);
		}

	}
}

