using GFY_GymForYou.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;

namespace GFY_GymForYou.Controllers.Admin
{
    [Route("Admin/[controller]/[action]")]
    public class ReportController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly IWebHostEnvironment _environment;
        private readonly string _apiUrl = "http://localhost:5214/apigateway";

        public ReportController(HttpClient httpClient, IWebHostEnvironment environment)
        {
            _httpClient = httpClient;
            _environment = environment;
        }

        public async Task<IActionResult> Index(int page = 1, int pageSize = 10, bool? isResolved = null)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }

            var response = await _httpClient.GetAsync($"{_apiUrl}/Report/GetAll");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Message"] = "Can't get List Report";
                return View(new List<ReportDTO>());
            }

            var json = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<APIResponse<IEnumerable<ReportDTO>>>(
                json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            var allReports = apiResponse?.Result?.ToList() ?? new List<ReportDTO>();

            if (isResolved.HasValue)
            {
                allReports = allReports
                    .Where(r => r.IsResolved == isResolved.Value)
                    .ToList();
            }

            // phân trang
            int totalItems = allReports.Count;
            var pagedData = allReports
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalItems = totalItems;
            ViewBag.FilterResolved = isResolved;

            return View("~/Views/Admin/Report/Index.cshtml", pagedData);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }

            var response = await _httpClient.GetAsync($"{_apiUrl}/Report/GetReportByID/{id}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Message"] = "Không thể lấy thông tin báo cáo.";
                return RedirectToAction("Index");
            }

            var json = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<APIResponse<ReportDTO>>(
                json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            if (apiResponse == null || apiResponse.Result == null)
            {
                TempData["Message"] = "Report does not expired.";
                return RedirectToAction("Index");
            }

            return View("~/Views/Admin/Report/Details.cshtml", apiResponse.Result);
        }


        [HttpPost]
        public async Task<IActionResult> ToggleResolved(int id)
        {
            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }

            var form = new MultipartFormDataContent();
            form.Add(new StringContent(id.ToString()), "id");

            var response = await _httpClient.PutAsync($"{_apiUrl}/Report/AcceptTheReport", form);

            if (!response.IsSuccessStatusCode)
            {
                TempData["Message"] = "Failed to update report status.";
                TempData["MessageType"] = "danger";
                return RedirectToAction("Details", new { id });
            }

            TempData["Message"] = "Report status updated successfully.";
            TempData["MessageType"] = "success";
            return RedirectToAction("Details", new { id });
        }

        [HttpPost]
        public async Task<IActionResult> Reject(int id)
        {
            var token = HttpContext.Session.GetString("JWTToken");
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var form = new MultipartFormDataContent();
            form.Add(new StringContent(id.ToString()), "id");

            var response = await _httpClient.PutAsync($"{_apiUrl}/Report/Reject", form);

            if (response.IsSuccessStatusCode)
            {
                TempData["Message"] = "Report rejected successfully.";
                TempData["MessageType"] = "warning";
            }
            else
            {
                TempData["Message"] = "Failed to reject report.";
                TempData["MessageType"] = "danger";
            }

            return RedirectToAction("Details", new { id });
        }


        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }

            var response = await _httpClient.DeleteAsync($"{_apiUrl}/Report/Delete/{id}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Message"] = "Failed to delete report.";
                TempData["MessageType"] = "danger";
            }
            else
            {
                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<object>>(json);

                if (apiResponse?.Code == "1000" || response.IsSuccessStatusCode)
                {
                    TempData["Message"] = "Report deleted successfully.";
                    TempData["MessageType"] = "success";
                }
                else
                {
                    TempData["Message"] = "Failed to delete report.";
                    TempData["MessageType"] = "danger";
                }
            }

            return RedirectToAction("Index");
        }

    }
}
