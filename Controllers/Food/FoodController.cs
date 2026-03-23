using GFY_GymForYou.HttpResponse;
using GFY_GymForYou.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace GFY_GymForYou.Controllers.Food
{
    public class FoodController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly IWebHostEnvironment _environment;
        private readonly string _apiUrl = "http://localhost:5214/apigateway";

        public FoodController(HttpClient httpClient, IWebHostEnvironment environment)
        {
            _httpClient = httpClient;
            _environment = environment;
        }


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
            var response = await _httpClient.GetAsync($"{_apiUrl}/Food/groups");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Message = "Can not load nutrition group";
                return View(new List<NutritionGroup>());
            }

            var content = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<APIResponse<List<NutritionGroup>>>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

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
                    var cartApi = JsonSerializer.Deserialize<APIResponse<int>>(cartJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (cartApi?.Code == "1000")
                    {
                        ViewBag.CartCount = cartApi.Result;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error while getting shopping cart: " + ex.Message);
            }
            //--------------------------

            return View(apiResponse?.Result ?? new List<NutritionGroup>());
        }

        // Hiển thị danh sách món ăn theo group
        public async Task<IActionResult> FoodsByGroup(string id)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            var response = await _httpClient.GetAsync($"{_apiUrl}/Food/foods/group/{id}");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Message = "Can not load foods.";
                return View(new List<Models.Food>());
            }

            var content = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<APIResponse<List<Models.Food>>>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            // Lấy thông tin tên nhóm
            var groupResponse = await _httpClient.GetAsync($"{_apiUrl}/Food/groups/{id}");
            if (groupResponse.IsSuccessStatusCode)
            {
                var groupContent = await groupResponse.Content.ReadAsStringAsync();
                var groupData = JsonSerializer.Deserialize<APIResponse<NutritionGroup>>(groupContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                ViewBag.GroupName = groupData?.Result?.Name ?? "Unknown Group";
            }
            else
            {
                ViewBag.GroupName = "Unknown Group";
            }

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
                    var cartApi = JsonSerializer.Deserialize<APIResponse<int>>(cartJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (cartApi?.Code == "1000")
                    {
                        ViewBag.CartCount = cartApi.Result;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error while getting shopping cart: " + ex.Message);
            }
            //--------------------------

            return View(apiResponse?.Result ?? new List<Models.Food>());
        }

        // Chi tiết món ăn
        public async Task<IActionResult> FoodDetail(int id)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            var response = await _httpClient.GetAsync($"{_apiUrl}/Food/foods/{id}");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Message = "Can not find that food";
                return View(null);
            }

            var content = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<APIResponse<Models.Food>>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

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
                    var cartApi = JsonSerializer.Deserialize<APIResponse<int>>(cartJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (cartApi?.Code == "1000")
                    {
                        ViewBag.CartCount = cartApi.Result;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error while getting shopping cart: " + ex.Message);
            }
            //--------------------------

            return View(apiResponse?.Result);
        }
    }
}
