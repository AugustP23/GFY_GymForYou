using GFY_GymForYou.Models.DTOs;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using GFY_GymForYou.HttpResponse;
using System.Text;
using Microsoft.AspNetCore.Hosting; // For IWebHostEnvironment
using System.IO;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;

namespace GFY_GymForYou.Controllers.Admin
{
    [Route("Admin/[controller]/[action]")]
    public class MuscleController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl;
        private readonly IWebHostEnvironment _webHostEnvironment; // For file system access

        public MuscleController(HttpClient httpClient, IConfiguration configuration, IWebHostEnvironment webHostEnvironment)
        {
            _httpClient = httpClient;
            _apiUrl = configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5214/apigateway";
            _webHostEnvironment = webHostEnvironment;
        }

        // Hiển thị danh sách nhóm cơ
        public async Task<IActionResult> Index(int page = 1, int pageSize = 10)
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
                    ViewBag.Message = "Error getting list group base.";
                    ViewBag.MessageType = "error";
                    return View(new List<MuscleGroupDTO>());
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<ApiResponse<List<MuscleGroupDTO>>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiResponse?.Code != "1000")
                {
                    ViewBag.Message = "Lỗi từ API: " + (apiResponse?.Result?.ToString() ?? "Không xác định");
                    ViewBag.MessageType = "error";
                    return View(new List<MuscleGroupDTO>());
                }

                var muscles = apiResponse.Result ?? new List<MuscleGroupDTO>();
                int totalItems = muscles.Count;

                var pagedData = muscles
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                ViewBag.CurrentPage = page;
                ViewBag.PageSize = pageSize;
                ViewBag.TotalItems = totalItems;

                // Ensure the image path is correct relative to wwwroot
                foreach (var muscle in pagedData)
                {
                    if (!string.IsNullOrEmpty(muscle.Image) && !muscle.Image.StartsWith("/"))
                    {
                        muscle.Image = $"/{muscle.Image.TrimStart('/')}";
                    }
                }

                return View("~/Views/Admin/Muscle/Index.cshtml", pagedData);
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Lỗi hệ thống: " + ex.Message;
                ViewBag.MessageType = "error";
                return View(new List<MuscleGroupDTO>());
            }
        }

        // Hiển thị form thêm mới
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Authentication"); // Redirect to login
            }

            return View("~/Views/Admin/Muscle/Create.cshtml", new MuscleGroupDTO());
        }

        // Xử lý thêm mới
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] MuscleGroupDTO muscleGroupDto)
        {
            var token = HttpContext.Session.GetString("JWTToken");
            var refreshToken = HttpContext.Session.GetString("RefreshToken");
            var tokenExpiry = DateTime.TryParse(HttpContext.Session.GetString("TokenExpiry"), out var expiry) ? expiry : DateTime.MinValue;

            if (string.IsNullOrEmpty(token))
            {
                ViewBag.Message = "Not logged in";
                ViewBag.MessageType = "error";
                return View("~/Views/Admin/Muscle/Create.cshtml", muscleGroupDto);
            }

            // Remove Image from ModelState validation if ImageFile is provided
            if (muscleGroupDto.ImageFile != null && muscleGroupDto.ImageFile.Length > 0)
            {
                ModelState.Remove("Image");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Message = "Dữ liệu không hợp lệ.";
                ViewBag.MessageType = "error";
                return View("~/Views/Admin/Muscle/Create.cshtml", muscleGroupDto);
            }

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
                    }
                    else
                    {
                        await LogoutSession();
                        ViewBag.Message = "Phiên đăng nhập hết hạn!";
                        ViewBag.MessageType = "error";
                        return View("~/Views/Admin/Muscle/Create.cshtml", muscleGroupDto);
                    }
                }

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                // Handle file upload
                if (muscleGroupDto.ImageFile != null && muscleGroupDto.ImageFile.Length > 0)
                {
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    var extension = Path.GetExtension(muscleGroupDto.ImageFile.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(extension))
                    {
                        ViewBag.Message = "Chỉ chấp nhận file ảnh (.jpg, .jpeg, .png, .gif).";
                        ViewBag.MessageType = "error";
                        return View("~/Views/Admin/Muscle/Create.cshtml", muscleGroupDto);
                    }

                    if (muscleGroupDto.ImageFile.Length > 5 * 1024 * 1024)
                    {
                        ViewBag.Message = "Kích thước file không được vượt quá 5MB.";
                        ViewBag.MessageType = "error";
                        return View("~/Views/Admin/Muscle/Create.cshtml", muscleGroupDto);
                    }

                    var fileName = $"{Guid.NewGuid()}{extension}";
                    var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", fileName);
                    var imagesDir = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
                    if (!Directory.Exists(imagesDir))
                    {
                        Directory.CreateDirectory(imagesDir);
                    }

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await muscleGroupDto.ImageFile.CopyToAsync(stream);
                    }

                    muscleGroupDto.Image = $"/uploads/{fileName}";
                }
                else if (string.IsNullOrEmpty(muscleGroupDto.Image))
                {
                    ViewBag.Message = "Vui lòng chọn một file ảnh.";
                    ViewBag.MessageType = "error";
                    return View("~/Views/Admin/Muscle/Create.cshtml", muscleGroupDto);
                }

                var jsonContent = new StringContent(JsonSerializer.Serialize(muscleGroupDto), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{_apiUrl}/MuscleGroups", jsonContent);
                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<MuscleGroupDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiResponse?.Code == "1000")
                {
                    ViewBag.Message = "Created successfully!";
                    ViewBag.MessageType = "success";
                    return RedirectToAction(nameof(Index));
                }

                //ViewBag.Message = "Create failed: " + (apiResponse?.Message ?? "Unknown error");
                ViewBag.MessageType = "error";
                return View("~/Views/Admin/Muscle/Create.cshtml", muscleGroupDto);
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Lỗi hệ thống: " + ex.Message;
                ViewBag.MessageType = "error";
                return View("~/Views/Admin/Muscle/Create.cshtml", muscleGroupDto);
            }
        }

        // Hiển thị form chỉnh sửa
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Authentication"); // Redirect to login
            }
            try
            {
                var response = await _httpClient.GetAsync($"{_apiUrl}/MuscleGroups/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Lỗi khi lấy thông tin nhóm cơ.";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(Index));
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<MuscleGroupDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiResponse?.Code != "1000" || apiResponse.Result == null)
                {
                    ViewBag.Message = "Nhóm cơ không tồn tại.";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(Index));
                }

                return View("~/Views/Admin/Muscle/Edit.cshtml", apiResponse.Result);
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Lỗi hệ thống: " + ex.Message;
                ViewBag.MessageType = "error";
                return RedirectToAction(nameof(Index));
            }
        }

        // Xử lý chỉnh sửa
        [HttpPost]
        public async Task<IActionResult> Edit(int id, MuscleGroupDTO muscleGroupDto)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Authentication"); // Redirect to login
            }
            // Remove Image from ModelState validation if ImageFile is provided
            if (muscleGroupDto.ImageFile != null && muscleGroupDto.ImageFile.Length > 0)
            {
                ModelState.Remove("Image");
            }

            if (!ModelState.IsValid)
            {
                return View("~/Views/Admin/Muscle/Edit.cshtml", muscleGroupDto);
            }

            if (id != muscleGroupDto.ID)
            {
                ViewBag.Message = "ID không khớp.";
                ViewBag.MessageType = "error";
                return View("~/Views/Admin/Muscle/Edit.cshtml", muscleGroupDto);
            }

            try
            {
                // Handle file upload if a new image is provided
                if (muscleGroupDto.ImageFile != null && muscleGroupDto.ImageFile.Length > 0)
                {
                    // Xử lý file upload như hiện tại
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    var extension = Path.GetExtension(muscleGroupDto.ImageFile.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(extension))
                    {
                        ModelState.AddModelError("ImageFile", "Chỉ chấp nhận file ảnh (.jpg, .jpeg, .png, .gif).");
                        return View("~/Views/Admin/ExerciseCategory/Edit.cshtml", muscleGroupDto);
                    }

                    if (muscleGroupDto.ImageFile.Length > 5 * 1024 * 1024)
                    {
                        ModelState.AddModelError("ImageFile", "Kích thước file không được vượt quá 5MB.");
                        return View("~/Views/Admin/ExerciseCategory/Edit.cshtml", muscleGroupDto);
                    }

                    var fileName = $"{Guid.NewGuid()}{extension}";
                    var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "Uploads", fileName);
                    var imagesDir = Path.Combine(_webHostEnvironment.WebRootPath, "Uploads");
                    if (!Directory.Exists(imagesDir))
                    {
                        Directory.CreateDirectory(imagesDir);
                    }

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await muscleGroupDto.ImageFile.CopyToAsync(stream);
                    }

                    muscleGroupDto.Image = $"/Uploads/{fileName}";
                }
                // Nếu không có ImageFile mới, giữ nguyên Image hiện tại
                else if (string.IsNullOrEmpty(muscleGroupDto.Image))
                {
                    // Lấy lại Image từ API hoặc từ model hiện tại nếu cần
                    var currentCategory = await _httpClient.GetAsync($"{_apiUrl}/ExerciseCategories/{id}");
                    if (currentCategory.IsSuccessStatusCode)
                    {
                        var json = await currentCategory.Content.ReadAsStringAsync();
                        var apiResponse = JsonSerializer.Deserialize<APIResponse<ExerciseCategoryDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (apiResponse?.Code == "1000" && apiResponse.Result != null)
                        {
                            muscleGroupDto.Image = apiResponse.Result.Image;
                        }
                    }
                }

                // Serialize and send to API
                var dtoToSend = new MuscleGroupDTO
                {
                    ID = muscleGroupDto.ID,
                    Name = muscleGroupDto.Name,
                    Image = muscleGroupDto.Image,
                    Description = muscleGroupDto.Description
                };

                var jsonContent = new StringContent(JsonSerializer.Serialize(dtoToSend), Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"{_apiUrl}/MuscleGroups", jsonContent);

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Lỗi khi cập nhật nhóm cơ.";
                    ViewBag.MessageType = "error";
                    return View("~/Views/Admin/Muscle/Edit.cshtml", muscleGroupDto);
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Lỗi hệ thống: " + ex.Message;
                ViewBag.MessageType = "error";
                return View("~/Views/Admin/Muscle/Edit.cshtml", muscleGroupDto);
            }
        }

        // Xử lý xóa
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{_apiUrl}/MuscleGroups/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Lỗi khi xóa nhóm cơ.";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(Index));
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Lỗi hệ thống: " + ex.Message;
                ViewBag.MessageType = "error";
                return RedirectToAction(nameof(Index));
            }
        }

        private async Task LogoutSession()
        {
            HttpContext.Response.Clear();
            HttpContext.Session.Clear();
            _httpClient.DefaultRequestHeaders.Clear();
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
    }
}