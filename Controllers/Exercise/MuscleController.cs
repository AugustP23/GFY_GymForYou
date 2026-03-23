using GFY_GymForYou.HttpResponse;
using GFY_GymForYou.Models.DTOs;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace GFY_GymForYou.Controllers.Exercise
{
    public class MuscleController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl;

        public MuscleController(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiUrl = configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5214/apigateway"; 
        }

        public async Task<IActionResult> ListMuscles(int page = 1)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            try
            {
                var response = await _httpClient.GetAsync($"{_apiUrl}/MuscleGroups");
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Lỗi khi lấy danh sách nhóm cơ.";
                    ViewBag.MessageType = "error";
                    return View(new List<MuscleGroupDTO>());
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<List<MuscleGroupDTO>>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiResponse?.Code != "1000")
                {
                    ViewBag.Message = "Lỗi từ API: " + (apiResponse?.Result?.ToString() ?? "Không xác định");
                    ViewBag.MessageType = "error";
                    return View(new List<MuscleGroupDTO>());
                }

                var muscles = apiResponse.Result ?? new List<MuscleGroupDTO>();

                // Xử lý đường dẫn hình ảnh
                foreach (var muscle in muscles)
                {
                    if (!string.IsNullOrEmpty(muscle.Image) && !muscle.Image.StartsWith("/"))
                    {
                        muscle.Image = $"/{muscle.Image.TrimStart('/')}";
                    }
                }

                // Phân trang
                int itemsPerPage = 8;
                int totalItems = muscles.Count;
                int totalPages = (int)Math.Ceiling((double)totalItems / itemsPerPage);

                // Đảm bảo page hợp lệ
                page = Math.Max(1, Math.Min(page, totalPages));

                var pagedMuscles = muscles
                    .Skip((page - 1) * itemsPerPage)
                    .Take(itemsPerPage)
                    .ToList();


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
                    Console.WriteLine("Lỗi khi lấy giỏ hàng: " + ex.Message);
                }
                //--------------------------

                // Truyền thông tin phân trang qua ViewBag
                ViewBag.CurrentPage = page;
                ViewBag.TotalPages = totalPages;

                return View(pagedMuscles);
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Lỗi hệ thống: " + ex.Message;
                ViewBag.MessageType = "error";
                return View(new List<MuscleGroupDTO>());
            }
        }
    }


}
