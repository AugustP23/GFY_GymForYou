using GFY_GymForYou.Models.DTOs;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using GFY_GymForYou.HttpResponse;
using System.Text;
using Microsoft.AspNetCore.Hosting;

namespace GFY_GymForYou.Controllers.Admin
{
    [Route("Admin/[controller]/[action]")]
    public class ExerciseCategoryController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ExerciseCategoryController(HttpClient httpClient, IConfiguration configuration, IWebHostEnvironment webHostEnvironment)
        {
            _httpClient = httpClient;
            _apiUrl = configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5214/apigateway";
            _webHostEnvironment = webHostEnvironment;

        }

        // Hiển thị danh sách danh mục bài tập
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
                var response = await _httpClient.GetAsync($"{_apiUrl}/ExerciseCategories");
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Error retrieving the list of exercise categories.";
                    ViewBag.MessageType = "error";
                    return View(new List<ExerciseCategoryDTO>());
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<List<ExerciseCategoryDTO>>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiResponse?.Code != "1000")
                {
                    ViewBag.Message = "API error: " + (apiResponse?.Result?.ToString() ?? "Unknown");
                    ViewBag.MessageType = "error";
                    return View(new List<ExerciseCategoryDTO>());
                }

                var categories = apiResponse.Result ?? new List<ExerciseCategoryDTO>();

                int totalItems = categories.Count;

                var pagedData = categories
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                ViewBag.CurrentPage = page;
                ViewBag.PageSize = pageSize;
                ViewBag.TotalItems = totalItems;

                // Ensure valid image paths
                foreach (var category in pagedData)
                {
                    if (!string.IsNullOrEmpty(category.Image) && !category.Image.StartsWith("/"))
                    {
                        category.Image = $"/{category.Image.TrimStart('/')}";
                    }
                }

                return View("~/Views/Admin/ExerciseCategory/Index.cshtml", pagedData);
            }
            catch (Exception ex)
            {
                ViewBag.Message = "System error: " + ex.Message;
                ViewBag.MessageType = "error";
                return View(new List<ExerciseCategoryDTO>());
            }
        }

        // Hiển thị form thêm mới
        public IActionResult Create()
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Authentication"); // Redirect to login
            }
            return View("~/Views/Admin/ExerciseCategory/Create.cshtml");
        }

        // Handle creation
        [HttpPost]
        public async Task<IActionResult> Create(ExerciseCategoryDTO exerciseCategoryDto)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Authentication"); // Redirect to login
            }
            // Remove Image from ModelState if ImageFile is provided
            if (exerciseCategoryDto.ImageFile != null && exerciseCategoryDto.ImageFile.Length > 0)
            {
                ModelState.Remove("Image");
            }

            if (!ModelState.IsValid)
            {
                return View("~/Views/Admin/ExerciseCategory/Create.cshtml", exerciseCategoryDto);
            }

            try
            {
                // Handle file upload
                if (exerciseCategoryDto.ImageFile != null && exerciseCategoryDto.ImageFile.Length > 0)
                {
                    // Validate file type
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    var extension = Path.GetExtension(exerciseCategoryDto.ImageFile.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(extension))
                    {
                        ModelState.AddModelError("ImageFile", "Only image files (.jpg, .jpeg, .png, .gif) are accepted.");
                        return View("~/Views/Admin/ExerciseCategory/Create.cshtml", exerciseCategoryDto);
                    }

                    // Validate file size (e.g., max 5MB)
                    if (exerciseCategoryDto.ImageFile.Length > 5 * 1024 * 1024)
                    {
                        ModelState.AddModelError("ImageFile", "File size must not exceed 5MB.");
                        return View("~/Views/Admin/ExerciseCategory/Create.cshtml", exerciseCategoryDto);
                    }

                    // Generate unique file name
                    var fileName = $"{Guid.NewGuid()}{extension}";
                    var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "Uploads", fileName);

                    // Ensure the images directory exists
                    var imagesDir = Path.Combine(_webHostEnvironment.WebRootPath, "Uploads");
                    if (!Directory.Exists(imagesDir))
                    {
                        Directory.CreateDirectory(imagesDir);
                    }

                    // Save the file
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await exerciseCategoryDto.ImageFile.CopyToAsync(stream);
                    }

                    // Set the Image property
                    exerciseCategoryDto.Image = $"/Uploads/{fileName}";
                }

                // Serialize and send to API
                var dtoToSend = new ExerciseCategoryDTO
                {
                    Name = exerciseCategoryDto.Name,
                    Image = exerciseCategoryDto.Image,
                    Description = exerciseCategoryDto.Description
                };

                var jsonContent = new StringContent(JsonSerializer.Serialize(dtoToSend), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{_apiUrl}/ExerciseCategories", jsonContent);

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Error adding exercise category.";
                    ViewBag.MessageType = "error";
                    return View("~/Views/Admin/ExerciseCategory/Create.cshtml", exerciseCategoryDto);
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<ExerciseCategoryDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiResponse?.Code != "1000")
                {
                    ViewBag.Message = "API error: " + (apiResponse?.Result?.ToString() ?? "Unknown");
                    ViewBag.MessageType = "error";
                    return View("~/Views/Admin/ExerciseCategory/Create.cshtml", exerciseCategoryDto);
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Message = "System error: " + ex.Message;
                ViewBag.MessageType = "error";
                return View("~/Views/Admin/ExerciseCategory/Create.cshtml", exerciseCategoryDto);
            }
        }

        // Display edit form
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
                var response = await _httpClient.GetAsync($"{_apiUrl}/ExerciseCategories/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Error retrieving exercise category information.";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(Index));
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<ExerciseCategoryDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiResponse?.Code != "1000" || apiResponse.Result == null)
                {
                    ViewBag.Message = "Exercise category does not exist.";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(Index));
                }

                return View("~/Views/Admin/ExerciseCategory/Edit.cshtml", apiResponse.Result);
            }
            catch (Exception ex)
            {
                ViewBag.Message = "System error: " + ex.Message;
                ViewBag.MessageType = "error";
                return RedirectToAction(nameof(Index));
            }
        }

        // Handle editing
        [HttpPost]
        public async Task<IActionResult> Edit(int id, ExerciseCategoryDTO exerciseCategoryDto)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Authentication"); // Redirect to login
            }
            // Remove Image from ModelState if ImageFile is provided
            if (exerciseCategoryDto.ImageFile != null && exerciseCategoryDto.ImageFile.Length > 0)
            {
                ModelState.Remove("Image");
            }

            if (!ModelState.IsValid)
            {
                return View("~/Views/Admin/ExerciseCategory/Edit.cshtml", exerciseCategoryDto);
            }

            if (id != exerciseCategoryDto.ID)
            {
                ViewBag.Message = "ID does not match.";
                ViewBag.MessageType = "error";
                return View("~/Views/Admin/ExerciseCategory/Edit.cshtml", exerciseCategoryDto);
            }

            try
            {
                // Handle file upload if a new image is provided
                if (exerciseCategoryDto.ImageFile != null && exerciseCategoryDto.ImageFile.Length > 0)
                {
                    // Handle file upload as current
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    var extension = Path.GetExtension(exerciseCategoryDto.ImageFile.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(extension))
                    {
                        ModelState.AddModelError("ImageFile", "Only image files (.jpg, .jpeg, .png, .gif) are accepted.");
                        return View("~/Views/Admin/ExerciseCategory/Edit.cshtml", exerciseCategoryDto);
                    }

                    if (exerciseCategoryDto.ImageFile.Length > 5 * 1024 * 1024)
                    {
                        ModelState.AddModelError("ImageFile", "File size must not exceed 5MB.");
                        return View("~/Views/Admin/ExerciseCategory/Edit.cshtml", exerciseCategoryDto);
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
                        await exerciseCategoryDto.ImageFile.CopyToAsync(stream);
                    }

                    exerciseCategoryDto.Image = $"/Uploads/{fileName}";
                }
                // If no new ImageFile is provided, retain the current Image
                else if (string.IsNullOrEmpty(exerciseCategoryDto.Image))
                {
                    // Retrieve Image from API or current model if needed
                    var currentCategory = await _httpClient.GetAsync($"{_apiUrl}/ExerciseCategories/{id}");
                    if (currentCategory.IsSuccessStatusCode)
                    {
                        var json = await currentCategory.Content.ReadAsStringAsync();
                        var apiResponse = JsonSerializer.Deserialize<APIResponse<ExerciseCategoryDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (apiResponse?.Code == "1000" && apiResponse.Result != null)
                        {
                            exerciseCategoryDto.Image = apiResponse.Result.Image;
                        }
                    }
                }

                // Serialize and send to API
                var dtoToSend = new ExerciseCategoryDTO
                {
                    ID = exerciseCategoryDto.ID,
                    Name = exerciseCategoryDto.Name,
                    Image = exerciseCategoryDto.Image,
                    Description = exerciseCategoryDto.Description
                };

                var jsonContent = new StringContent(JsonSerializer.Serialize(dtoToSend), Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"{_apiUrl}/ExerciseCategories", jsonContent);

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Error updating exercise category.";
                    ViewBag.MessageType = "error";
                    return View("~/Views/Admin/ExerciseCategory/Edit.cshtml", exerciseCategoryDto);
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Message = "System error: " + ex.Message;
                ViewBag.MessageType = "error";
                return View("~/Views/Admin/ExerciseCategory/Edit.cshtml", exerciseCategoryDto);
            }
        }

        // Handle deletion
        public async Task<IActionResult> Delete(int id)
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
                var response = await _httpClient.DeleteAsync($"{_apiUrl}/ExerciseCategories/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Error deleting exercise category.";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(Index));
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Message = "System error: " + ex.Message;
                ViewBag.MessageType = "error";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}