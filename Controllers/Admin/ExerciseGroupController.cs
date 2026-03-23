using GFY_GymForYou.HttpResponse;
using GFY_GymForYou.Models.DTOs;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using GFY_GymForYou.Models.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GFY_GymForYou.Controllers.Admin
{
    [Route("Admin/[controller]/[action]")]
    public class ExerciseGroupController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl;
        private readonly IWebHostEnvironment _webHostEnvironment; // For potential file system access

        public ExerciseGroupController(HttpClient httpClient, IConfiguration configuration, IWebHostEnvironment webHostEnvironment)
        {
            _httpClient = httpClient;
            _apiUrl = configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5214/apigateway";
            _webHostEnvironment = webHostEnvironment;
        }

        // Hiển thị danh sách nhóm bài tập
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
                var response = await _httpClient.GetAsync($"{_apiUrl}/ExerciseGroups");
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Lỗi khi lấy danh sách nhóm bài tập.";
                    ViewBag.MessageType = "error";
                    return View("~/Views/Admin/ExerciseGroup/Index.cshtml", new List<ExerciseGroupDTO>());
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<List<ExerciseGroupDTO>>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiResponse?.Code != "1000")
                {
                    ViewBag.Message = "Lỗi từ API: " + (apiResponse?.Result?.ToString() ?? "Không xác định");
                    ViewBag.MessageType = "error";
                    return View("~/Views/Admin/ExerciseGroup/Index.cshtml", new List<ExerciseGroupDTO>());
                }

                var exerciseGroups = apiResponse.Result ?? new List<ExerciseGroupDTO>();
                int totalItems = exerciseGroups.Count;

                var pagedData = exerciseGroups
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                ViewBag.CurrentPage = page;
                ViewBag.PageSize = pageSize;
                ViewBag.TotalItems = totalItems;

                // Adjust image paths if necessary
                foreach (var group in pagedData)
                {
                    if (!string.IsNullOrEmpty(group.Image) && !group.Image.StartsWith("/"))
                    {
                        group.Image = $"/{group.Image.TrimStart('/')}";
                    }
                }

                return View("~/Views/Admin/ExerciseGroup/Index.cshtml", pagedData);
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Lỗi hệ thống: " + ex.Message;
                ViewBag.MessageType = "error";
                return View("~/Views/Admin/ExerciseGroup/Index.cshtml", new List<ExerciseGroupDTO>());
            }
        }

        // Hiển thị chi tiết nhóm bài tập và các bài tập liên quan
        public async Task<IActionResult> Details(int id)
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
                // Lấy thông tin nhóm bài tập
                var groupResponse = await _httpClient.GetAsync($"{_apiUrl}/ExerciseGroups/{id}");
                if (!groupResponse.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Error retrieving exercise group information.";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(Index));
                }

                var groupJson = await groupResponse.Content.ReadAsStringAsync();
                var groupApiResponse = JsonSerializer.Deserialize<APIResponse<ExerciseGroupDTO>>(groupJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (groupApiResponse?.Code != "1000" || groupApiResponse.Result == null)
                {
                    ViewBag.Message = "Exercise group does not exist.";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(Index));
                }

                var exerciseGroup = groupApiResponse.Result;

                // Điều chỉnh đường dẫn hình ảnh nếu cần
                if (!string.IsNullOrEmpty(exerciseGroup.Image) && !exerciseGroup.Image.StartsWith("/"))
                {
                    exerciseGroup.Image = $"/{exerciseGroup.Image.TrimStart('/')}";
                }

                // Lấy danh sách bài tập của nhóm
                var exercisesResponse = await _httpClient.GetAsync($"{_apiUrl}/ExerciseGroups/{id}/exercises");
                if (!exercisesResponse.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Error retrieving exercise list for the group.";
                    ViewBag.MessageType = "error";
                    return View("~/Views/Admin/ExerciseGroup/Details.cshtml", exerciseGroup);
                }

                var exercisesJson = await exercisesResponse.Content.ReadAsStringAsync();
                var exercisesApiResponse = JsonSerializer.Deserialize<APIResponse<List<ExerciseGroupExercisesDTO>>>(exercisesJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (exercisesApiResponse?.Code != "1000")
                {
                    ViewBag.Message = "Error from API when retrieving exercises: " + (exercisesApiResponse?.Result?.ToString() ?? "Undefined");
                    ViewBag.MessageType = "error";
                    return View("~/Views/Admin/ExerciseGroup/Details.cshtml", exerciseGroup);
                }

                var exercises = exercisesApiResponse.Result ?? new List<ExerciseGroupExercisesDTO>();

                // Gắn danh sách bài tập vào ViewBag để hiển thị trong view
                ViewBag.Exercises = exercises;

                // Lấy danh sách danh mục
                var categoriesResponse = await _httpClient.GetAsync($"{_apiUrl}/ExerciseCategories"); // Giả định endpoint này tồn tại
                if (categoriesResponse.IsSuccessStatusCode)
                {
                    var categoriesJson = await categoriesResponse.Content.ReadAsStringAsync();
                    var categoriesApiResponse = JsonSerializer.Deserialize<APIResponse<List<ExerciseCategoryDTO>>>(categoriesJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (categoriesApiResponse?.Code == "1000" && categoriesApiResponse.Result != null)
                    {
                        ViewBag.Categories = categoriesApiResponse.Result.Select(c => new SelectListItem
                        {
                            Value = c.ID.ToString(),
                            Text = c.Name
                        }).ToList();
                    }
                    else
                    {
                        ViewBag.Categories = new List<SelectListItem>(); // Truyền danh sách rỗng nếu không lấy được
                    }
                }
                else
                {
                    ViewBag.Categories = new List<SelectListItem>(); // Truyền danh sách rỗng nếu API thất bại
                }

                return View("~/Views/Admin/ExerciseGroup/Details.cshtml", exerciseGroup);
            }
            catch (Exception ex)
            {
                ViewBag.Message = "System error: " + ex.Message;
                ViewBag.MessageType = "error";
                return RedirectToAction(nameof(Index));
            }
        }

        // Hiển thị form thêm mới
        public async Task<IActionResult> Create()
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
                // Lấy danh sách danh mục
                var categoryResponse = await _httpClient.GetAsync($"{_apiUrl}/ExerciseCategories");
                if (!categoryResponse.IsSuccessStatusCode)
                {
                    ViewBag.Message = $"Lỗi khi lấy danh sách danh mục: {categoryResponse.ReasonPhrase}";
                    ViewBag.MessageType = "error";
                    return View("~/Views/Admin/ExerciseGroup/Create.cshtml", new ExerciseGroupCreateViewModel());
                }

                var categoryJson = await categoryResponse.Content.ReadAsStringAsync();
                var categoryApiResponse = JsonSerializer.Deserialize<APIResponse<List<ExerciseCategoryDTO>>>(categoryJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (categoryApiResponse?.Code != "1000")
                {
                    ViewBag.Message = $"Lỗi từ API khi lấy danh mục: {categoryApiResponse?.Result?.ToString() ?? "Không xác định"}";
                    ViewBag.MessageType = "error";
                    return View("~/Views/Admin/ExerciseGroup/Create.cshtml", new ExerciseGroupCreateViewModel());
                }

                // Lấy danh sách bài tập
                var exerciseResponse = await _httpClient.GetAsync($"{_apiUrl}/Exercises");
                if (!exerciseResponse.IsSuccessStatusCode)
                {
                    ViewBag.Message = $"Lỗi khi lấy danh sách bài tập: {exerciseResponse.ReasonPhrase}";
                    ViewBag.MessageType = "error";
                    return View("~/Views/Admin/ExerciseGroup/Create.cshtml", new ExerciseGroupCreateViewModel());
                }

                var exerciseJson = await exerciseResponse.Content.ReadAsStringAsync();
                var exerciseApiResponse = JsonSerializer.Deserialize<APIResponse<List<ExerciseDTO>>>(exerciseJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (exerciseApiResponse?.Code != "1000")
                {
                    ViewBag.Message = $"Lỗi từ API khi lấy bài tập: {exerciseApiResponse?.Result?.ToString() ?? "Không xác định"}";
                    ViewBag.MessageType = "error";
                    return View("~/Views/Admin/ExerciseGroup/Create.cshtml", new ExerciseGroupCreateViewModel());
                }

                // Tạo ViewModel
                var viewModel = new ExerciseGroupCreateViewModel
                {
                    ExerciseGroup = new CreateExerciseGroupDTO { Exercises = new List<ExerciseGroupExercisesDTO>() },
                    Categories = categoryApiResponse.Result.Select(c => new SelectListItem
                    {
                        Value = c.ID.ToString(),
                        Text = c.Name
                    }).ToList(),
                    Exercises = exerciseApiResponse.Result.Select(e => new SelectListItem
                    {
                        Value = e.ID.ToString(),
                        Text = e.Name
                    }).ToList()
                };

                return View("~/Views/Admin/ExerciseGroup/Create.cshtml", viewModel);
            }
            catch (Exception ex)
            {
                ViewBag.Message = $"Lỗi hệ thống: {ex.Message}";
                ViewBag.MessageType = "error";
                return View("~/Views/Admin/ExerciseGroup/Create.cshtml", new ExerciseGroupCreateViewModel());
            }
        }

        // Xử lý thêm mới
        [HttpPost]
        public async Task<IActionResult> Create(ExerciseGroupCreateViewModel viewModel, IFormFile ImageFile)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Authentication"); // Redirect to login
            }
            // Remove validation errors for optional fields
            ModelState.Remove("ExerciseGroup.Image");
            ModelState.Remove("ExerciseGroup.Exercises");

            // Handle image file upload if provided
            if (ImageFile != null && ImageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images/exercise-groups");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);

                try
                {
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await ImageFile.CopyToAsync(stream);
                    }
                    viewModel.ExerciseGroup.Image = $"/images/exercise-groups/{fileName}";
                }
                catch (Exception ex)
                {
                    ViewBag.Message = $"Lỗi khi tải lên hình ảnh: {ex.Message}";
                    ViewBag.MessageType = "error";
                    viewModel.Categories = await GetCategoriesAsync();
                    viewModel.Exercises = await GetExercisesAsync();
                    return View("~/Views/Admin/ExerciseGroup/Create.cshtml", viewModel);
                }
            }
            else
            {
                viewModel.ExerciseGroup.Image = null; // Image is optional
            }

            // Initialize Exercises list if null
            viewModel.ExerciseGroup.Exercises = viewModel.ExerciseGroup.Exercises ?? new List<ExerciseGroupExercisesDTO>();

            // Add selected exercises to the Exercises list
            if (viewModel.SelectedExerciseIds != null && viewModel.SelectedExerciseIds.Count > 0)
            {
                viewModel.ExerciseGroup.Exercises.Clear(); // Clear any existing exercises
                for (int i = 0; i < viewModel.SelectedExerciseIds.Count; i++)
                {
                    viewModel.ExerciseGroup.Exercises.Add(new ExerciseGroupExercisesDTO
                    {
                        ExerciseID = viewModel.SelectedExerciseIds[i],
                        Order = i + 1,
                        Sets = null, // Can be enhanced with form inputs
                        Reps = null,
                        RestTime = null
                    });
                }
            }

            // Validate the ModelState
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                ViewBag.Message = $"Validation errors: {string.Join("; ", errors)}";
                ViewBag.MessageType = "error";
                viewModel.Categories = await GetCategoriesAsync();
                viewModel.Exercises = await GetExercisesAsync();
                return View("~/Views/Admin/ExerciseGroup/Create.cshtml", viewModel);
            }

            try
            {
                // Log the payload for debugging
                var payload = JsonSerializer.Serialize(viewModel.ExerciseGroup, new JsonSerializerOptions { WriteIndented = true });
                Console.WriteLine($"Sending payload: {payload}");

                // Send the CreateExerciseGroupDTO to the API
                var jsonContent = new StringContent(payload, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{_apiUrl}/ExerciseGroups/with-exercises", jsonContent);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    ViewBag.Message = $"Lỗi khi gọi API: {response.ReasonPhrase}. Chi tiết: {errorContent}";
                    ViewBag.MessageType = "error";
                    viewModel.Categories = await GetCategoriesAsync();
                    viewModel.Exercises = await GetExercisesAsync();
                    return View("~/Views/Admin/ExerciseGroup/Create.cshtml", viewModel);
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<object>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiResponse?.Code != "1000")
                {
                    ViewBag.Message = $"Lỗi từ API: {apiResponse?.Result?.ToString() ?? "Không xác định"}";
                    ViewBag.MessageType = "error";
                    viewModel.Categories = await GetCategoriesAsync();
                    viewModel.Exercises = await GetExercisesAsync();
                    return View("~/Views/Admin/ExerciseGroup/Create.cshtml", viewModel);
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Message = $"Lỗi hệ thống: {ex.Message}";
                ViewBag.MessageType = "error";
                viewModel.Categories = await GetCategoriesAsync();
                viewModel.Exercises = await GetExercisesAsync();
                return View("~/Views/Admin/ExerciseGroup/Create.cshtml", viewModel);
            }
        }

        // Controllers/Admin/ExerciseGroupController.cs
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
                // Lấy thông tin nhóm bài tập
                var groupResponse = await _httpClient.GetAsync($"{_apiUrl}/ExerciseGroups/{id}");
                if (!groupResponse.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Lỗi khi lấy thông tin nhóm bài tập.";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(Index));
                }

                var groupJson = await groupResponse.Content.ReadAsStringAsync();
                var groupApiResponse = JsonSerializer.Deserialize<APIResponse<ExerciseGroupDTO>>(groupJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (groupApiResponse?.Code != "1000" || groupApiResponse.Result == null)
                {
                    ViewBag.Message = "Nhóm bài tập không tồn tại.";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(Index));
                }

                // Ánh xạ sang ViewModel
                var model = new ExerciseGroupViewModel
                {
                    ID = groupApiResponse.Result.ID,
                    Name = groupApiResponse.Result.Name,
                    CategoryID = groupApiResponse.Result.CategoryID,
                    Description = groupApiResponse.Result.Description,
                    VipOnly = groupApiResponse.Result.VipOnly,
                    Image = groupApiResponse.Result.Image,
                    DifficultyLevel = groupApiResponse.Result.DifficultyLevel,
                    Status = groupApiResponse.Result.Status
                };

                // Lấy danh sách bài tập của nhóm
                var exercisesResponse = await _httpClient.GetAsync($"{_apiUrl}/ExerciseGroups/{id}/exercises");
                if (exercisesResponse.IsSuccessStatusCode)
                {
                    var exercisesJson = await exercisesResponse.Content.ReadAsStringAsync();
                    var exercisesApiResponse = JsonSerializer.Deserialize<APIResponse<List<ExerciseGroupExercisesDTO>>>(exercisesJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (exercisesApiResponse?.Code == "1000" && exercisesApiResponse.Result != null)
                    {
                        model.Exercises = exercisesApiResponse.Result.Select(e => new ExerciseGroupExercisesEditViewModel
                        {
                            ExerciseId = e.ExerciseID,
                            Sequence = e.Order,
                            NumberOfSets = e.Sets ?? 0,
                            Repetitions = e.Reps ?? 0,
                            RestDuration = e.RestTime ?? 0
                        }).ToList();
                    }
                }

                // Lấy danh sách Category và Exercise cho dropdown
                ViewBag.Categories = await GetCategoriesAsync();
                ViewBag.Exercises = await GetExercisesAsync();

                return View("~/Views/Admin/ExerciseGroup/Edit.cshtml", model);
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Lỗi hệ thống: " + ex.Message;
                ViewBag.MessageType = "error";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ExerciseGroupViewModel model)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Authentication"); // Redirect to login
            }

            // Remove validation for Image since it's optional
            ModelState.Remove("Image");

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                ViewBag.ModelStateErrors = errors;
                ViewBag.Message = "Please check the input data. Error details: " + string.Join(", ", errors);
                ViewBag.MessageType = "error";
                ViewBag.Categories = await GetCategoriesAsync();
                ViewBag.Exercises = await GetExercisesAsync();
                return View("~/Views/Admin/ExerciseGroup/Edit.cshtml", model);
            }

            try
            {
                // Handle image upload if a new image is provided
                if (model.ImageFile != null && model.ImageFile.Length > 0)
                {
                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads/exercise-groups");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    var extension = Path.GetExtension(model.ImageFile.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(extension))
                    {
                        ModelState.AddModelError("ImageFile", "Only image files (.jpg, .jpeg, .png, .gif) are accepted.");
                        ViewBag.Categories = await GetCategoriesAsync();
                        ViewBag.Exercises = await GetExercisesAsync();
                        return View("~/Views/Admin/ExerciseGroup/Edit.cshtml", model);
                    }

                    if (model.ImageFile.Length > 5 * 1024 * 1024) // Giới hạn 5MB
                    {
                        ModelState.AddModelError("ImageFile", "File size must not exceed 5MB.");
                        ViewBag.Categories = await GetCategoriesAsync();
                        ViewBag.Exercises = await GetExercisesAsync();
                        return View("~/Views/Admin/ExerciseGroup/Edit.cshtml", model);
                    }

                    var fileName = Guid.NewGuid().ToString() + extension;
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.ImageFile.CopyToAsync(stream);
                    }

                    model.Image = $"/uploads/exercise-groups/{fileName}";
                }
                else
                {
                    // Nếu không upload ảnh mới, giữ giá trị Image từ form (đã được gửi qua hidden input)
                    if (string.IsNullOrEmpty(model.Image))
                    {
                        // Lấy lại ảnh từ API nếu không có giá trị từ form
                        var currentGroupResponse = await _httpClient.GetAsync($"{_apiUrl}/ExerciseGroups/{id}");
                        if (currentGroupResponse.IsSuccessStatusCode)
                        {
                            var json = await currentGroupResponse.Content.ReadAsStringAsync();
                            var apiResponse = JsonSerializer.Deserialize<APIResponse<ExerciseGroupDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                            if (apiResponse?.Code == "1000" && apiResponse.Result != null)
                            {
                                model.Image = apiResponse.Result.Image ?? model.Image;
                            }
                        }
                    }
                }

                // Chuẩn bị dữ liệu gửi API
                var createDto = new
                {
                    Name = model.Name,
                    CategoryID = model.CategoryID,
                    Description = model.Description,
                    VipOnly = model.VipOnly,
                    Image = model.Image,
                    DifficultyLevel = model.DifficultyLevel,
                    Status = model.Status,
                    Exercises = model.Exercises.Select(e => new
                    {
                        ExerciseID = e.ExerciseId,
                        Order = e.Sequence,
                        Sets = e.NumberOfSets,
                        Reps = e.Repetitions,
                        RestTime = e.RestDuration
                    }).ToList()
                };

                var content = new StringContent(JsonSerializer.Serialize(createDto), Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"{_apiUrl}/ExerciseGroups/{id}/with-exercises", content);

                if (response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Cập nhật nhóm bài tập thành công!";
                    ViewBag.MessageType = "success";
                    return RedirectToAction(nameof(Index));
                }

                var errorJson = await response.Content.ReadAsStringAsync();
                var errorResponse = JsonSerializer.Deserialize<APIResponse<string>>(errorJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                ViewBag.Message = $"Lỗi từ API: {errorResponse?.Result ?? "Không xác định"}";
                ViewBag.MessageType = "error";
                ViewBag.Categories = await GetCategoriesAsync();
                ViewBag.Exercises = await GetExercisesAsync();
                return View("~/Views/Admin/ExerciseGroup/Edit.cshtml", model);
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Lỗi hệ thống: " + ex.Message;
                ViewBag.MessageType = "error";
                ViewBag.Categories = await GetCategoriesAsync();
                ViewBag.Exercises = await GetExercisesAsync();
                return View("~/Views/Admin/ExerciseGroup/Edit.cshtml", model);
            }
        }



        // Xử lý xóa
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
                var response = await _httpClient.DeleteAsync($"{_apiUrl}/ExerciseGroups/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Lỗi khi xóa nhóm bài tập.";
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

        // Phương thức hỗ trợ để lấy danh sách danh mục
        private async Task<List<SelectListItem>> GetCategoriesAsync()
        {
            var response = await _httpClient.GetAsync($"{_apiUrl}/ExerciseCategories");
            if (!response.IsSuccessStatusCode) return new List<SelectListItem>();

            var json = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<APIResponse<List<ExerciseCategoryDTO>>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (apiResponse?.Code != "1000") return new List<SelectListItem>();

            return apiResponse.Result.Select(c => new SelectListItem
            {
                Value = c.ID.ToString(),
                Text = c.Name
            }).ToList();
        }

        // Phương thức hỗ trợ để lấy danh sách bài tập
        private async Task<List<SelectListItem>> GetExercisesAsync()
        {
            var response = await _httpClient.GetAsync($"{_apiUrl}/Exercises");
            if (!response.IsSuccessStatusCode) return new List<SelectListItem>();

            var json = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<APIResponse<List<ExerciseDTO>>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (apiResponse?.Code != "1000") return new List<SelectListItem>();

            return apiResponse.Result.Select(e => new SelectListItem
            {
                Value = e.ID.ToString(),
                Text = e.Name
            }).ToList();
        }


        public class APIResponse<T>
        {
            public string Code { get; set; }
            public T Result { get; set; }

            // No Message property
        }


    }
}