using System.Text.Json;
using GFY_GymForYou.Models.DTOs;
using MailKit.Search;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using X.PagedList;
using X.PagedList.Extensions;

namespace GFY_GymForYou.Controllers
{
    public class RecommendGymController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly IWebHostEnvironment _environment;
        private readonly string _apiUrl = "http://localhost:5214/apigateway";

        public RecommendGymController(HttpClient httpClient, IWebHostEnvironment environment)
        {
            _httpClient = httpClient;
            _environment = environment;
        }
        public async Task<IActionResult> Index(string? city, string? searchTerm, int page = 1)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }

            var user = JsonConvert.DeserializeObject<AccountDTO>(userJson);

            city ??= ExtractCityFromAddress(user?.Address ?? "");

            await _httpClient.PostAsync($"{_apiUrl}/Location/assign-gym-by-city/{user.Id}", null);

            var response = await _httpClient.GetAsync($"{_apiUrl}/location/recommend-locations?city={city}");
            var list = new List<LocationMapDTO>();

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var apiResult = JsonConvert.DeserializeObject<APIResponse<List<LocationMapDTO>>>(json);
                list = apiResult?.Result ?? new List<LocationMapDTO>();
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                list = list.Where(gym => gym.RecommendLocation.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)).ToList();
            }



            ViewBag.SelectedCity = city;
            ViewBag.SearchTerm = searchTerm;
            ViewBag.Cities = new List<string>
    {
        "An Giang", "Ba Ria - Vung Tau", "Bac Giang", "Bac Kan", "Bac Lieu", "Bac Ninh", "Ben Tre", "Binh Dinh",
        "Binh Duong", "Binh Phuoc", "Binh Thuan", "Ca Mau", "Can Tho", "Cao Bang", "Da Nang", "Dak Lak",
        "Dak Nong", "Dien Bien", "Dong Nai", "Dong Thap", "Gia Lai", "Ha Giang", "Ha Nam", "Ha Noi",
        "Ha Tinh", "Hai Duong", "Hai Phong", "Hau Giang", "Hoa Binh", "Hung Yen", "Khanh Hoa", "Kien Giang",
        "Kon Tum", "Lai Chau", "Lam Dong", "Lang Son", "Lao Cai", "Long An", "Nam Dinh", "Nghe An",
        "Ninh Binh", "Ninh Thuan", "Phu Tho", "Phu Yen", "Quang Binh", "Quang Nam", "Quang Ngai",
        "Quang Ninh", "Quang Tri", "Soc Trang", "Son La", "Tay Ninh", "Thai Binh", "Thai Nguyen",
        "Thanh Hoa", "Thua Thien Hue", "Tien Giang", "TP.HCM", "Tra Vinh", "Tuyen Quang",
        "Vinh Long", "Vinh Phuc", "Yen Bai"
    };

            //them cart count
            var accountId = HttpContext.Session.GetString("AccountID") ?? "0";
            ViewBag.AccountId = accountId;

            ViewBag.CartCount = 0;
            try
            {
                var cartRes = await _httpClient.GetAsync($"{_apiUrl}/Cart/GetCartCount/{accountId}");
                if (cartRes.IsSuccessStatusCode)
                {
                    var cartJson = await cartRes.Content.ReadAsStringAsync();
                    var cartApi = System.Text.Json.JsonSerializer.Deserialize<APIResponse<int>>(cartJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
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
            //--------------------------

            return View(list.ToPagedList(page, 6));
        }

        private string ExtractCityFromAddress(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                return "";

            var parts = address.Split(',', StringSplitOptions.RemoveEmptyEntries)
                               .Select(p => p.Trim())
                               .ToList();

            if (parts.Count >= 2 && parts[^1].Length <= 5)
                return string.Join(" ", parts.Skip(Math.Max(0, parts.Count - 2)));
            else
                return parts.Last();
        }

    }
}
