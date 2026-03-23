using GFY_GymForYou.Models.DTOs;
using GFY_GymForYou.HttpResponse;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using GFY_GymForYou.Models.ViewModels;
using System.Text;

namespace GFY_GymForYou.Controllers.Trainers
{
    public class TrainerTimeSlotController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly string _apiUrl;

        public TrainerTimeSlotController(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _apiUrl = configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5214/apigateway";
        }

        [HttpGet]
        public async Task<IActionResult> Index(int trainerId, int page = 1)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }

            int pageSize = 100;
            int weekOffset = page - 1;

            string url = $"{_apiUrl}/TrainerTimeSlot/trainer/{trainerId}/paged?page=1&pageSize={pageSize}&weekOffset={weekOffset}";

            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Không thể tải danh sách TimeSlot.";
                return View(new PagedSlotResult { Items = new List<TrainerTimeSlotDTO>() });
            }

            var content = await response.Content.ReadAsStringAsync();
            var apiResult = JsonSerializer.Deserialize<APIResponse<PagedSlotResult>>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            //var now = DateTime.Now; // hoặc lấy từ session nếu bạn muốn đồng bộ

            //// Tự động xóa các slot "Done" đã qua
            //var expiredSlotIds = apiResult?.Result?.Items
            //    .Where(slot =>
            //        slot.Status == "Booked" &&
            //        slot.Date.HasValue &&
            //        slot.Date.Value.Add(slot.EndTime) < now)
            //    .Select(slot => slot.ID)
            //    .ToList();

            //if (expiredSlotIds != null && expiredSlotIds.Any())
            //{
            //    foreach (var id in expiredSlotIds)
            //    {
            //        await _httpClient.DeleteAsync($"{_apiUrl}/TrainerTimeSlot/{id}");
            //    }

            //    // Load lại danh sách sau khi xoá
            //    response = await _httpClient.GetAsync(url);
            //    content = await response.Content.ReadAsStringAsync();
            //    apiResult = JsonSerializer.Deserialize<APIResponse<PagedSlotResult>>(content, new JsonSerializerOptions
            //    {
            //        PropertyNameCaseInsensitive = true
            //    });
            //}
            var trainerID = HttpContext.Session.GetString("TrainerID");
            ViewBag.TrainerId = trainerID;

            // Get trainer avatar URL
            string avatarUrl = Url.Content("~/images/default-trainer.jpg"); // Default avatar image
            if (!string.IsNullOrEmpty(trainerID))
            {
                var trainerResponse = await _httpClient.GetAsync($"{_apiUrl}/Trainers/{trainerID}");
                if (trainerResponse.IsSuccessStatusCode)
                {
                    var trainerJson = await trainerResponse.Content.ReadAsStringAsync();
                    var trainerApiResponse = JsonSerializer.Deserialize<APIResponse<TrainerDTO>>(trainerJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (trainerApiResponse?.Code == "1000" && trainerApiResponse.Result != null)
                    {
                        var trainer = trainerApiResponse.Result;
                        if (!string.IsNullOrEmpty(trainer.AvatarUrl))
                        {
                            avatarUrl = trainer.AvatarUrl.StartsWith("http")
                                ? trainer.AvatarUrl
                                : $"http://localhost:5002/{trainer.AvatarUrl.TrimStart('/')}";
                        }
                    }
                }
            }
            ViewBag.TrainerAvatar = avatarUrl;


            var baseMonday = GetStartOfWeek(DateTime.Today);
            var startDate = baseMonday.AddDays(weekOffset * 7);
            var endDate = startDate.AddDays(6);

            ViewBag.TrainerId = trainerId;
            ViewBag.CurrentPage = page;
            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;
            ViewBag.TotalPages = 4;

            return View(apiResult?.Result ?? new PagedSlotResult { Items = new List<TrainerTimeSlotDTO>() });
        }


        private DateTime GetStartOfWeek(DateTime date)
        {
            var diff = (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;
            return date.AddDays(-diff).Date;
        }

        [HttpGet]
        public IActionResult Create(int trainerId)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            ViewBag.TrainerId = trainerId;
            return View(new TrainerTimeSlotCreateDTO { TrainerID = trainerId });
        }

        [HttpPost]
        public async Task<IActionResult> Create(TrainerTimeSlotCreateDTO dto)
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
            {
                ViewBag.TrainerId = dto.TrainerID;
                return View(dto);
            }

            var json = JsonSerializer.Serialize(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{_apiUrl}/TrainerTimeSlot", content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "TimeSlot created successfully!";
                return RedirectToAction("Index", new { trainerId = dto.TrainerID });
            }
            else
            {
                ViewBag.Error = $"Failed to create TimeSlot: {responseContent}";
                ViewBag.TrainerId = dto.TrainerID;
                return RedirectToAction("Index", new { trainerId = dto.TrainerID });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            var response = await _httpClient.GetAsync($"{_apiUrl}/TrainerTimeSlot/{id}");
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Unable to load TimeSlot information for editing.";
                return RedirectToAction("Index");
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<APIResponse<TrainerTimeSlotDTO>>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (result?.Result == null)
            {
                TempData["Error"] = "TimeSlot not found.";
                return RedirectToAction("Index");
            }

            var dto = result.Result;

            var updateDTO = new TrainerTimeSlotUpdateDTO
            {
                ID = dto.ID,
                TrainerID = dto.TrainerID,
                Date = dto.Date,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                Price = dto.Price,
            };

            ViewBag.TrainerId = dto.TrainerID;
            return View(updateDTO);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(TrainerTimeSlotUpdateDTO dto)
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
            {
                ViewBag.TrainerId = dto.TrainerID;
                return View(dto);
            }

            var json = JsonSerializer.Serialize(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"{_apiUrl}/TrainerTimeSlot/{dto.ID}", content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "TimeSlot updated successfully!";
                return RedirectToAction("Index", new { trainerId = dto.TrainerID });
            }
            else
            {
                ViewBag.Error = $"Failed to update TimeSlot: {responseContent}";
                ViewBag.TrainerId = dto.TrainerID;
                return View(dto);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, int trainerId)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            var response = await _httpClient.DeleteAsync($"{_apiUrl}/TrainerTimeSlot/{id}");
            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "TimeSlot deleted successfully!";
            }
            else
            {
                var content = await response.Content.ReadAsStringAsync();
                TempData["Error"] = $"Failed to delete TimeSlot: {content}";
            }

            return RedirectToAction("Index", new { trainerId });
        }

        [HttpGet]
        public async Task<IActionResult> GetBookingDetails(int id)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }

            string url = $"{_apiUrl}/TrainerTimeSlot/{id}";
            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Could not load booking information.";
                return PartialView("_BookingDetailsModal", new TrainerTimeSlotDTO());
            }

            var content = await response.Content.ReadAsStringAsync();
            var apiResult = JsonSerializer.Deserialize<APIResponse<TrainerTimeSlotDTO>>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (apiResult?.Result == null || apiResult.Result.Booking == null)
            {
                ViewBag.Error = "Booking information not found.";
                return PartialView("_BookingDetailsModal", new TrainerTimeSlotDTO());
            }

            return PartialView("_BookingDetailsModal", apiResult.Result);
        }

    }
}
