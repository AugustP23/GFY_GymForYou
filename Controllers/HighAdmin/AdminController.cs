using GFY_GymForYou.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace GFY_GymForYou.Controllers.HighAdmin
{
    [Route("HighAdmin/[controller]/[action]")]

    public class AdminController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly IWebHostEnvironment _environment;
        private readonly string _apiUrl = "http://localhost:5214/apigateway";

        public AdminController(HttpClient httpClient, IWebHostEnvironment environment)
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
            var response = await _httpClient.GetAsync($"{_apiUrl}/Account/GetAll");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Message"] = "Can't get List Customer";
                return View(new List<AccountDTO>());
            }

            var json = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<APIResponse<IEnumerable<AccountDTO>>>(
                json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            // Lọc các account có RoleId == 2 (Khách hàng)
            var accounts = apiResponse?.Result?
                .Where(a => a.RoleName == "Customer" && a.Status == "Active")
                .ToList() ?? new List<AccountDTO>();

            return View("~/Views/HighAdmin/Admin/Index.cshtml", accounts);
        }
    }
}
