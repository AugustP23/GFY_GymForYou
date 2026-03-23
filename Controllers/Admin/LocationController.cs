using GFY_GymForYou.Models.DTOs;
using GFY_GymForYou.UtilityTools;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.JSInterop.Infrastructure;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace GFY_GymForYou.Controllers.Admin
{
    [Route("Admin/[controller]/[action]")]
    public class LocationController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly IWebHostEnvironment _environment;
        private readonly string _apiUrl = "http://localhost:5214/apigateway";

        public LocationController(HttpClient httpClient, IWebHostEnvironment environment)
        {
            _httpClient = httpClient;
            _environment = environment;
        }

        public async Task<IActionResult> ListGymAndYoga(int page = 1, int pageSize = 10)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }

            var response = await _httpClient.GetAsync($"{_apiUrl}/Location/all");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Message"] = "Can't get List Gym and Yoga";
                return View(new List<LocationMapDTO>());
            }

            var json = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<APIResponse<IEnumerable<LocationMapDTO>>>(
                json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            var allLocations = apiResponse?.Result?.ToList() ?? new List<LocationMapDTO>();
            int totalItems = allLocations.Count;

            var pagedData = allLocations
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalItems = totalItems;

            return View("~/Views/Admin/Location/ListGymAndYoga.cshtml", pagedData);
        }


        [HttpGet("/Admin/Location/EditLocation/{id}")]
        public async Task<IActionResult> EditLocation(int id)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            if (string.IsNullOrEmpty(token))
            {
                ViewBag.Message = "Not logged in yet";
                ViewBag.MessageType = "error";
                return View("~/Views/Admin/Location/EditLocation.cshtml", new LocationMapCUDTO());
            }

            try
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var response = await _httpClient.GetAsync($"{_apiUrl}/Location/{id}");

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Can't get Location";
                    ViewBag.MessageType = "error";
                    return View("~/Views/Admin/Location/EditLocation.cshtml", new LocationMapCUDTO());
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<LocationMapCUDTO>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (apiResponse?.Result == null)
                {
                    ViewBag.Message = "The location does not exist";
                    ViewBag.MessageType = "error";
                    return View("~/Views/Admin/Location/EditLocation.cshtml", new LocationMapCUDTO());
                }

                return View("~/Views/Admin/Location/EditLocation.cshtml", apiResponse.Result);
            }
            catch (Exception ex)
            {
                ViewBag.Message = "System error: " + ex.Message;
                ViewBag.MessageType = "error";
                return View("~/Views/Admin/Location/EditLocation.cshtml", new LocationMapCUDTO());
            }
        }

        [HttpPost("/Admin/Location/EditLocation")]
        public async Task<IActionResult> EditLocation([FromForm] LocationMapCUDTO updateDto)
        {
            var token = HttpContext.Session.GetString("JWTToken");
            var refreshToken = HttpContext.Session.GetString("RefreshToken");
            var tokenExpiry = DateTime.Parse(HttpContext.Session.GetString("TokenExpiry"));

            try
            {
                // Refresh token nếu cần
                if (tokenExpiry.AddMinutes(5) <= DateTime.Now)
                {
                    var refreshRes = await _httpClient.PostAsJsonAsync($"{_apiUrl}/Authentication/RefeshToken", new { RefreshToken = refreshToken });
                    var refreshJson = await refreshRes.Content.ReadAsStringAsync();
                    var refreshData = JsonSerializer.Deserialize<APIResponse<ApplicationUser>>(refreshJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (refreshData?.Code == "1000")
                    {
                        token = refreshData.Result.Token;
                        HttpContext.Session.SetString("JWTToken", token);
                        HttpContext.Session.SetString("RefreshToken", refreshData.Result.RefreshToken);
                        HttpContext.Session.SetString("TokenExpiry", refreshData.Result.RefreshTokenExpiryTime.ToString());
                        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    }
                    else
                    {
                        await LogoutSession();
                        ViewBag.Message = "The login session expires!";
                        ViewBag.MessageType = "error";
                        return View("~/Views/Admin/Location/EditLocation.cshtml", updateDto);
                    }
                }

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var jsonContent = new StringContent(JsonSerializer.Serialize(updateDto), Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"{_apiUrl}/Location/{updateDto.Id}", jsonContent); // ✅ FIX URL với Id
                var json = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<APIResponse<string>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                Console.WriteLine("JSON response: " + json);

                if (result?.Code == "1000")
                {
                    ViewBag.Message = "Update successful!";
                    ViewBag.MessageType = "success";
                }
                else
                {
                    ViewBag.Message = $"Update failed (Code: {result?.Code})";
                    ViewBag.MessageType = "error";
                }

                return View("~/Views/Admin/Location/EditLocation.cshtml", updateDto); // ✅ Trả về đúng view EditLocation
            }
            catch (Exception ex)
            {
                ViewBag.Message = "System error: " + ex.Message;
                ViewBag.MessageType = "error";
                return View("~/Views/Admin/Location/EditLocation.cshtml", updateDto);
            }
        }

        private async Task LogoutSession()
        {
            HttpContext.Response.Clear();
            HttpContext.Session.Clear();
            _httpClient.DefaultRequestHeaders.Clear();
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }

        [HttpGet("/Admin/Location/CreateLocation")]
        public IActionResult CreateLocation()
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");

            if (string.IsNullOrEmpty(token))
            {
                ViewBag.Message = "You must be logged in to access this page.";
                ViewBag.MessageType = "error";
                return View("~/Views/Admin/Location/CreateLocation.cshtml", new LocationMapCUDTO());
            }

            return View("~/Views/Admin/Location/CreateLocation.cshtml", new LocationMapCUDTO());
        }


        [HttpPost]
        public async Task<IActionResult> CreateLocation([FromForm] LocationMapCUDTO dto)
        {
            var token = HttpContext.Session.GetString("JWTToken");
            if (string.IsNullOrEmpty(token))
            {
                ViewBag.Message = "Not logged in";
                ViewBag.MessageType = "error";
                return View(dto);
            }

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            try
            {
                dto.Status = "Active";
                var jsonContent = new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{_apiUrl}/Location", jsonContent);
                var json = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<APIResponse<LocationMapCUDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (result?.Code == "1000")
                {
                    ViewBag.Message = "Created successfully!";
                    ViewBag.MessageType = "success";
                    return RedirectToAction("ListGymAndYoga", "Location");
                }

                ViewBag.Message = "Create failed";
                ViewBag.MessageType = "error";
                return View("~/Views/Admin/Location/CreateLocation.cshtml", dto);

            }
            catch (Exception ex)
            {
                ViewBag.Message = ex.Message;
                ViewBag.MessageType = "error";
                return View("~/Views/Admin/Location/CreateLocation.cshtml", dto);

            }
        }
        [HttpPost]
        public async Task<IActionResult> DeleteLocation(int id)
        {
            var token = HttpContext.Session.GetString("JWTToken");
            if (string.IsNullOrEmpty(token))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            try
            {
                var response = await _httpClient.DeleteAsync($"{_apiUrl}/Location/{id}");
                var json = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<APIResponse<string>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                return RedirectToAction("ListGymAndYoga", "Location");
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

    }
}
