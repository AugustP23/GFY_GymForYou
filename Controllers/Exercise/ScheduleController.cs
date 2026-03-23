using GFY_GymForYou.HttpResponse;
using GFY_GymForYou.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using System.Text.Json;

namespace GFY_GymForYou.Controllers.Exercise
{
    public class ScheduleController : Controller
    {
        private readonly HttpClient _httpClient;
        private const string GatewayBaseUrl = "http://localhost:5214/apigateway/schedules";

        public ScheduleController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

       
        public async Task<IActionResult> Index(DateTime? week)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            var year = DateTime.Now.Year;
            var weekStart = week?.Date ?? GetCurrentMonday();

      
            var accountJson = HttpContext.Session.GetString("UserInfo");
            if (string.IsNullOrEmpty(accountJson))
                return RedirectToAction("Login", "Authentication");

            var account = JsonSerializer.Deserialize<AccountSessionDTO>(accountJson);
            var accountId = account?.Id ?? 0;

            if (accountId == 0)
                return RedirectToAction("Login", "Authentication");

            // ✅ Gửi lên API Gateway với cả week và accountId
            var apiUrl = $"{GatewayBaseUrl}?week={weekStart:yyyy-MM-dd}&accountId={accountId}";

            var response = await _httpClient.GetFromJsonAsync<APIResponse<List<ScheduleEntryDTO>>>(apiUrl);

            ViewBag.WeekStart = weekStart;
            ViewBag.WeekList = GetAllWeeksInYear(year);
            ViewBag.AccountId = accountId;

            return View(response?.Result ?? new List<ScheduleEntryDTO>());
        }


        private List<WeekRangeDTO> GetAllWeeksInYear(int year)
        {
            var firstDay = new DateTime(year, 1, 1);

            // Điều chỉnh về thứ Hai đầu tiên
            while (firstDay.DayOfWeek != DayOfWeek.Monday)
                firstDay = firstDay.AddDays(1);

            var weeks = new List<WeekRangeDTO>();
            var current = firstDay;

            while (current.Year <= year)
            {
                weeks.Add(new WeekRangeDTO { Start = current });
                current = current.AddDays(7);
            }

            return weeks;
        }


        [HttpPost]
         
        public async Task<IActionResult> Create(ScheduleEntryDTO dto)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            int accountId = GetCurrentAccountId();
            if (accountId == 0)
                return RedirectToAction("Login", "Authentication");

            dto.AccountId = accountId; 

            var response = await _httpClient.PostAsJsonAsync(GatewayBaseUrl, dto);
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index", new { week = dto.WeekStart.ToString("yyyy-MM-dd") });

            TempData["Error"] = await response.Content.ReadAsStringAsync();
            return RedirectToAction("Index", new { week = dto.WeekStart.ToString("yyyy-MM-dd") });
        }


        [HttpPost]
         
        public async Task<IActionResult> Update(ScheduleEntryDTO dto)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            if (dto.Id <= 0)
            {
                TempData["Error"] = "Invalid ScheduleEntry ID.";
                return RedirectToAction("Index", new { week = dto.WeekStart.ToString("yyyy-MM-dd") });
            }

            int accountId = GetCurrentAccountId();
            if (accountId == 0)
                return RedirectToAction("Login", "Authentication");

            dto.AccountId = accountId; 

            var response = await _httpClient.PutAsJsonAsync($"{GatewayBaseUrl}/{dto.Id}", dto);
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index", new { week = dto.WeekStart.ToString("yyyy-MM-dd") });

            TempData["Error"] = await response.Content.ReadAsStringAsync();
            return RedirectToAction("Index", new { week = dto.WeekStart.ToString("yyyy-MM-dd") });
        }



        // POST: /Schedule/Delete
        [HttpPost]
         
        public async Task<IActionResult> Delete(int id, DateTime week)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            var response = await _httpClient.DeleteAsync($"{GatewayBaseUrl}/{id}");
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index", new { week = week.ToString("yyyy-MM-dd") });

            TempData["Error"] = await response.Content.ReadAsStringAsync();
            return RedirectToAction("Index", new { week = week.ToString("yyyy-MM-dd") });
        }

        private DateTime GetCurrentMonday()
        {
            var today = DateTime.Today;
            int diff = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
            return today.AddDays(-diff);
        }


        private int GetCurrentAccountId()
        {
            var accountJson = HttpContext.Session.GetString("UserInfo");
            if (string.IsNullOrEmpty(accountJson)) return 0;

            var account = JsonSerializer.Deserialize<AccountSessionDTO>(accountJson);
            return account?.Id ?? 0;
        }


    }
}
