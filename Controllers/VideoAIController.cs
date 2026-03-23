using GFY_GymForYou.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace GFY_GymForYou.Controllers
{
    public class VideoAIController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl = "http://localhost:5214/apigateway";

        public VideoAIController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IActionResult> Index()
        {
            PoseStatusDTO poseStatus = null;

            try
            {
                var response = await _httpClient.GetAsync($"{_apiUrl}/APP/status");
                var json = await response.Content.ReadAsStringAsync();
                Console.WriteLine("✅ JSON từ Flask: " + json);

                if (response.IsSuccessStatusCode)
                {
                    poseStatus = JsonSerializer.Deserialize<PoseStatusDTO>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }
                else
                {
                    Console.WriteLine("❌ StatusCode: " + response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Exception khi gọi Flask: " + ex.Message);
                ViewBag.Error = $"Không thể lấy dữ liệu từ Flask: {ex.Message}";
            }


            return View(poseStatus);
        }
    }
}
