using GFY_GymForYou.HttpResponse;
using GFY_GymForYou.Models.DTOs;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace GFY_GymForYou.Controllers.Exercise
{
    public class ExerciseController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl;

        public ExerciseController(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            
            _apiUrl = configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5214/apigateway";
        }

        public IActionResult ExerciseDetails()
        {
            return View("~/Views/Exercise/ExerciseDetails.cshtml");

        }

        public async Task<IActionResult> ListExercises(int page = 1, string categoryId = "", string difficulty = "")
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
                // Lấy danh sách categories từ API
                var categoryResponse = await _httpClient.GetAsync($"{_apiUrl}/ExerciseCategories");
                if (!categoryResponse.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Lỗi khi lấy danh sách danh mục.";
                    ViewBag.MessageType = "error";
                    ViewBag.Categories = new List<ExerciseCategoryDTO>();
                }
                else
                {
                    var categoryJson = await categoryResponse.Content.ReadAsStringAsync();
                    var categoryApiResponse = JsonSerializer.Deserialize<APIResponse<List<ExerciseCategoryDTO>>>(categoryJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    ViewBag.Categories = categoryApiResponse?.Code == "1000" ? categoryApiResponse.Result : new List<ExerciseCategoryDTO>();
                }

                // Lấy danh sách exercises
                var exerciseUrl = string.IsNullOrEmpty(categoryId)
                    ? $"{_apiUrl}/Exercises"
                    : $"{_apiUrl}/Exercises/category/{categoryId}";

                var response = await _httpClient.GetAsync(exerciseUrl);
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Lỗi khi lấy danh sách bài tập.";
                    ViewBag.MessageType = "error";
                    return View(new List<ExerciseDTO>());
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<List<ExerciseDTO>>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiResponse?.Code != "1000")
                {
                    ViewBag.Message = "Lỗi từ API: " + (apiResponse?.Result?.ToString() ?? "Không xác định");
                    ViewBag.MessageType = "error";
                    return View(new List<ExerciseDTO>());
                }

                var exercises = apiResponse.Result ?? new List<ExerciseDTO>();

                // Lọc theo độ khó nếu có giá trị difficulty
                if (!string.IsNullOrEmpty(difficulty))
                {
                    exercises = exercises.Where(e => e.Difficulty_level?.ToLower() == difficulty.ToLower()).ToList();
                }

                foreach (var exercise in exercises)
                {
                    if (!string.IsNullOrEmpty(exercise.Video) && !exercise.Video.StartsWith("/"))
                    {
                        exercise.Video = $"/{exercise.Video.TrimStart('/')}";
                    }
                }

                // Phân trang
                int itemsPerPage = 5;
                int totalItems = exercises.Count;
                int totalPages = (int)Math.Ceiling((double)totalItems / itemsPerPage);

                // Đảm bảo page hợp lệ
                page = Math.Max(1, Math.Min(page, totalPages));

                var pagedExercises = exercises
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


                // Truyền thông tin phân trang, categoryId và difficulty
                ViewBag.CurrentPage = page;
                ViewBag.TotalPages = totalPages;
                ViewBag.CategoryId = categoryId;
                ViewBag.Difficulty = difficulty; // Thêm ViewBag.Difficulty để view giữ trạng thái dropdown



                return View(pagedExercises);
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Lỗi hệ thống: " + ex.Message;
                ViewBag.MessageType = "error";
                ViewBag.Categories = new List<ExerciseCategoryDTO>();
                return View(new List<ExerciseDTO>());
            }
        }

        public async Task<IActionResult> ListExercisesByMuscle(int muscleGroupId, int page = 1)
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
                var response = await _httpClient.GetAsync($"{_apiUrl}/Exercises/muscle/{muscleGroupId}");
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Lỗi khi lấy danh sách bài tập theo nhóm cơ.";
                    ViewBag.MessageType = "error";
                    return View(new List<ExerciseDTO>());
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<List<ExerciseDTO>>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiResponse?.Code != "1000")
                {
                    ViewBag.Message = "Lỗi từ API: " + (apiResponse?.Result?.ToString() ?? "Không xác định");
                    ViewBag.MessageType = "error";
                    return View(new List<ExerciseDTO>());
                }

                var exercises = apiResponse.Result ?? new List<ExerciseDTO>();

                foreach (var exercise in exercises)
                {
                    if (!string.IsNullOrEmpty(exercise.Video) && !exercise.Video.StartsWith("/"))
                    {
                        exercise.Video = $"/{exercise.Video.TrimStart('/')}";
                    }
                }

                // Phân trang
                int itemsPerPage = 5;
                int totalItems = exercises.Count;
                int totalPages = (int)Math.Ceiling((double)totalItems / itemsPerPage);

                // Đảm bảo page hợp lệ
                page = Math.Max(1, Math.Min(page, totalPages));

                var pagedExercises = exercises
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

                // Truyền thông tin phân trang và muscleGroupId
                ViewBag.MuscleGroupId = muscleGroupId;
                ViewBag.CurrentPage = page;
                ViewBag.TotalPages = totalPages;

                return View(pagedExercises);
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Lỗi hệ thống: " + ex.Message;
                ViewBag.MessageType = "error";
                return View(new List<ExerciseDTO>());
            }
        }

        public async Task<IActionResult> Detailss(int id)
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
                var response = await _httpClient.GetAsync($"{_apiUrl}/Exercises/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Lỗi khi lấy thông tin bài tập.";
                    ViewBag.MessageType = "error";
                    return View("~/Views/Exercise/Detailss.cshtml", new ExerciseDTO());
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<ExerciseDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiResponse?.Code != "1000" || apiResponse.Result == null)
                {
                    ViewBag.Message = "Bài tập không tồn tại.";
                    ViewBag.MessageType = "error";
                    return View("~/Views/Exercise/Detailss.cshtml", new ExerciseDTO());
                }

                var exercise = apiResponse.Result;

                if (!string.IsNullOrEmpty(exercise.Video) && !exercise.Video.StartsWith("/"))
                {
                    exercise.Video = $"/{exercise.Video.TrimStart('/')}";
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
                    Console.WriteLine("Lỗi khi lấy giỏ hàng: " + ex.Message);
                }

                return View("~/Views/Exercise/Detailss.cshtml", exercise);
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Lỗi hệ thống: " + ex.Message;
                ViewBag.MessageType = "error";
                return View("~/Views/Exercise/Detailss.cshtml", new ExerciseDTO());
            }
        }
    }
}