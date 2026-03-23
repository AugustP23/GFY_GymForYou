using GFY_GymForYou.HttpResponse;
using GFY_GymForYou.Models.DTOs;
using GFY_GymForYou.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace GFY_GymForYou.Controllers.Trainers
{
   
    public class TrainerBookingController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl;

        public TrainerBookingController(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiUrl = configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5214/apigateway";
        }

        [HttpGet]
        public async Task<IActionResult> Create(int trainerId, int timeSlotId)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }

            var slotResponse = await _httpClient.GetAsync($"{_apiUrl}/api/TrainerTimeSlot/{timeSlotId}");

            if (!slotResponse.IsSuccessStatusCode)
            {
                ViewBag.Error = "Could not load TimeSlot information.";
                return View();
            }

            var json = await slotResponse.Content.ReadAsStringAsync();
            var apiResult = JsonSerializer.Deserialize<APIResponse<TrainerTimeSlotDTO>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            ViewBag.TrainerId = trainerId;
            ViewBag.TimeSlot = apiResult.Result;

            return View(new TrainerBookingCreateDTO
            {
                TrainerID = trainerId,
                TimeSlotID = timeSlotId,
                BookingDate = DateTime.Today
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create(TrainerBookingCreateDTO dto)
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
                return View(dto);
            }

            var json = JsonSerializer.Serialize(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{_apiUrl}/api/TrainerBooking", content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Booking created successfully!";
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.Error = "Error creating booking: " + responseContent;
                return View(dto);
            }
        }

        [HttpGet]
        public async Task<IActionResult> TimeSlots(int trainerId, int page = 1)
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
            int weekOffset = page - 1; // Current week is offset = 0

            string url = $"{_apiUrl}/TrainerTimeSlot/trainer/{trainerId}/paged?page=1&pageSize={pageSize}&weekOffset={weekOffset}";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Could not load trainer's schedule.";
                return View(new List<TrainerTimeSlotDTO>());
            }

            var json = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<APIResponse<PagedSlotResult>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            var baseMonday = GetStartOfWeek(DateTime.Today);
            var startDate = baseMonday.AddDays(weekOffset * 7);
            var endDate = startDate.AddDays(6);

            ViewBag.TrainerId = trainerId;
            ViewBag.CurrentPage = page;
            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;
            ViewBag.TotalPages = 4;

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

            return View(apiResponse.Result);
        }


        private DateTime GetStartOfWeek(DateTime date)
        {
            var diff = (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;
            return date.AddDays(-diff).Date;
        }




        [HttpPost]
        public async Task<IActionResult> TimeSlots(int trainerId, int accountId, string[] selectedSlots)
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
                if (selectedSlots == null || !selectedSlots.Any())
                {
                    ViewBag.Error = "Please select at least one slot.";

                    var initialResponse = await _httpClient.GetAsync($"{_apiUrl}/TrainerTimeSlot/trainer/{trainerId}");
                    if (!initialResponse.IsSuccessStatusCode)
                    {
                        ViewBag.Error += " Could not load the list of slots.";
                        return View(new List<TrainerTimeSlotDTO>());
                    }

                    var initialJson = await initialResponse.Content.ReadAsStringAsync();
                    var initialSlotResponse = JsonSerializer.Deserialize<APIResponse<List<TrainerTimeSlotDTO>>>(initialJson, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new APIResponse<List<TrainerTimeSlotDTO>> { Result = new List<TrainerTimeSlotDTO>() };

                    return View(initialSlotResponse.Result);
                }

                var bookings = selectedSlots.Select(slotId =>
                {
                    if (!int.TryParse(slotId, out int timeSlotId))
                        throw new ArgumentException($"Invalid slot ID: {slotId}");
                    return new TrainerBookingCreateDTO
                    {
                        TrainerID = trainerId,
                        TimeSlotID = timeSlotId,
                        BookingDate = DateTime.Today,
                        AccountID = accountId
                    };
                }).ToList();

                var bulkDto = new TrainerBookingCreateMultipleDTO
                {
                    AccountID = accountId,
                    Bookings = bookings
                };

                var requestJson = JsonSerializer.Serialize(bulkDto);
                using var content = new StringContent(requestJson, Encoding.UTF8, "application/json");

                var bulkResponse = await _httpClient.PostAsync($"{_apiUrl}/api/TrainerBooking/BulkCreate", content);
                var bulkResponseContent = await bulkResponse.Content.ReadAsStringAsync();

                if (bulkResponse.IsSuccessStatusCode)
                {
                    var bookingResult = JsonSerializer.Deserialize<APIResponse<List<TrainerBookingDTO>>>(bulkResponseContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    TempData["Success"] = "Booking created successfully!";
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    var errorResponse = JsonSerializer.Deserialize<APIResponse<object>>(bulkResponseContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new APIResponse<object> { Result = bulkResponseContent };

                    ViewBag.Error = $"Error creating booking: {errorResponse.Result}";

                    var slotResponse = await _httpClient.GetAsync($"{_apiUrl}/TrainerTimeSlot/trainer/{trainerId}");
                    if (!slotResponse.IsSuccessStatusCode)
                    {
                        ViewBag.Error += " Could not reload the list of slots.";
                        return View(new List<TrainerTimeSlotDTO>());
                    }

                    var slotJson = await slotResponse.Content.ReadAsStringAsync();
                    var slotListResponse = JsonSerializer.Deserialize<APIResponse<List<TrainerTimeSlotDTO>>>(slotJson, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new APIResponse<List<TrainerTimeSlotDTO>> { Result = new List<TrainerTimeSlotDTO>() };

                    return View(slotListResponse.Result);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"An error occurred: {ex.Message}";

                var slotResponse = await _httpClient.GetAsync($"{_apiUrl}/TrainerTimeSlot/trainer/{trainerId}");
                if (!slotResponse.IsSuccessStatusCode)
                {
                    ViewBag.Error += " Could not reload the list of slots.";
                    return View(new List<TrainerTimeSlotDTO>());
                }

                var slotJson = await slotResponse.Content.ReadAsStringAsync();
                var slotListResponse = JsonSerializer.Deserialize<APIResponse<List<TrainerTimeSlotDTO>>>(slotJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new APIResponse<List<TrainerTimeSlotDTO>> { Result = new List<TrainerTimeSlotDTO>() };

                return View(slotListResponse.Result);
            }
        }
    }
}