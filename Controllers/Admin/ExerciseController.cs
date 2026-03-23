using GFY_GymForYou.HttpResponse;
using GFY_GymForYou.Models.DTOs;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using GFY_GymForYou.Models.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using GFY_GymForYou.Controllers.Exercise;

namespace GFY_GymForYou.Controllers.Admin
{
    [Route("Admin/[controller]/[action]")]
    public class ExerciseController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl;
        private readonly IWebHostEnvironment _webHostEnvironment; // For file system access
        private readonly ILogger _logger;


        public ExerciseController(HttpClient httpClient, IConfiguration configuration, IWebHostEnvironment webHostEnvironment, ILogger<ExerciseController> logger)
        {
            _httpClient = httpClient;
            _apiUrl = configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5214/apigateway";
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;

        }

        // Display list of exercises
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
                var response = await _httpClient.GetAsync($"{_apiUrl}/Exercises");
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Error retrieving the list of exercises.";
                    ViewBag.MessageType = "error";
                    return View("~/Views/Admin/Exercise/Index.cshtml", new List<ExerciseDTO>());
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<List<ExerciseDTO>>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiResponse?.Code != "1000")
                {
                    ViewBag.Message = "API error: " + (apiResponse?.Result?.ToString() ?? "Unknown");
                    ViewBag.MessageType = "error";
                    return View("~/Views/Admin/Exercise/Index.cshtml", new List<ExerciseDTO>());
                }

                var exercises = apiResponse.Result ?? new List<ExerciseDTO>();
                int totalItems = exercises.Count;

                var pagedData = exercises
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                ViewBag.CurrentPage = page;
                ViewBag.PageSize = pageSize;
                ViewBag.TotalItems = totalItems;

                // Normalize video paths
                foreach (var exercise in pagedData) // Only process the paginated list
                {
                    if (!string.IsNullOrEmpty(exercise.Video) && !exercise.Video.StartsWith("/"))
                    {
                        exercise.Video = $"/{exercise.Video.TrimStart('/')}";
                    }
                }

                return View("~/Views/Admin/Exercise/Index.cshtml", pagedData); // Return pagedData instead of exercises
            }
            catch (Exception ex)
            {
                ViewBag.Message = "System error: " + ex.Message;
                ViewBag.MessageType = "error";
                return View("~/Views/Admin/Exercise/Index.cshtml", new List<ExerciseDTO>());
            }
        }

        // Display create form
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
                var viewModel = new ExerciseCreateViewModel
                {
                    Exercise = new ExerciseSimpleDTO
                    {
                        ExerciseDetails = new List<ExerciseDetailCreateOrUpdateDTO> { new ExerciseDetailCreateOrUpdateDTO() } // First step
                    },
                    Categories = await GetCategoriesAsync(),
                    MuscleGroups = await GetMuscleGroupsAsync()
                };

                if (!viewModel.Categories.Any() || !viewModel.MuscleGroups.Any())
                {
                    ViewBag.Message = "Error retrieving categories or muscle groups.";
                    ViewBag.MessageType = "error";
                }

                return View("~/Views/Admin/Exercise/Create.cshtml", viewModel);
            }
            catch (Exception ex)
            {
                ViewBag.Message = "System error: " + ex.Message;
                ViewBag.MessageType = "error";
                return View("~/Views/Admin/Exercise/Create.cshtml", new ExerciseCreateViewModel());
            }
        }

        // Handle creation
        [HttpPost]
        public async Task<IActionResult> Create(
            ExerciseCreateViewModel viewModel,
            IFormFile? VideoFile,
            List<IFormFile>? ExerciseDetailImages)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Authentication");
            }

            // Remove video validation if optional
            ModelState.Remove("Exercise.Video");

            // Validate ExerciseDetails descriptions
            if (viewModel.Exercise.ExerciseDetails == null || !viewModel.Exercise.ExerciseDetails.Any())
            {
                ModelState.AddModelError("Exercise.ExerciseDetails", "At least one exercise step is required.");
            }
            else
            {
                var descriptions = viewModel.Exercise.ExerciseDetails
                    .Select(d => d.Description?.Trim().ToLower())
                    .Where(d => !string.IsNullOrWhiteSpace(d))
                    .ToList();
                if (descriptions.Count != viewModel.Exercise.ExerciseDetails.Count)
                {
                    ModelState.AddModelError("Exercise.ExerciseDetails", "Step descriptions cannot be empty.");
                }
                else if (descriptions.Distinct().Count() != descriptions.Count)
                {
                    ModelState.AddModelError("Exercise.ExerciseDetails", "Duplicate step descriptions found.");
                }
            }

            // Handle VideoFile upload (if provided)
            if (VideoFile != null && VideoFile.Length > 0)
            {
                var videosFolder = Path.Combine(_webHostEnvironment.WebRootPath, "videos/exercises");
                if (!Directory.Exists(videosFolder))
                    Directory.CreateDirectory(videosFolder);

                var videoFileName = Guid.NewGuid() + Path.GetExtension(VideoFile.FileName);
                var videoPath = Path.Combine(videosFolder, videoFileName);

                using (var stream = new FileStream(videoPath, FileMode.Create))
                {
                    await VideoFile.CopyToAsync(stream);
                }

                viewModel.Exercise.Video = $"/videos/exercises/{videoFileName}";
            }

            // Handle upload of step images for ExerciseDetails
            if (ExerciseDetailImages != null && ExerciseDetailImages.Count > 0)
            {
                var imgFolder = Path.Combine(_webHostEnvironment.WebRootPath, "img/exercise-steps");
                if (!Directory.Exists(imgFolder))
                    Directory.CreateDirectory(imgFolder);

                for (int i = 0; i < ExerciseDetailImages.Count; i++)
                {
                    var file = ExerciseDetailImages[i];
                    if (file != null && file.Length > 0 && i < viewModel.Exercise.ExerciseDetails.Count)
                    {
                        var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                        var filePath = Path.Combine(imgFolder, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        // Assign image path to each step
                        viewModel.Exercise.ExerciseDetails[i].img = $"/img/exercise-steps/{fileName}";
                    }
                }
            }

            if (!ModelState.IsValid)
            {
                viewModel.Categories = await GetCategoriesAsync();
                viewModel.MuscleGroups = await GetMuscleGroupsAsync();
                return View("~/Views/Admin/Exercise/Create.cshtml", viewModel);
            }

            try
            {
                var exerciseDto = viewModel.Exercise;
                var jsonContent = new StringContent(JsonSerializer.Serialize(exerciseDto), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{_apiUrl}/Exercises", jsonContent);

                if (!response.IsSuccessStatusCode)
                {
                    var errorJson = await response.Content.ReadAsStringAsync();
                    var errorResponse = JsonSerializer.Deserialize<APIResponse<string>>(errorJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    ViewBag.Message = errorResponse?.Result ?? "Error adding exercise.";
                    ViewBag.MessageType = "error";

                    viewModel.Categories = await GetCategoriesAsync();
                    viewModel.MuscleGroups = await GetMuscleGroupsAsync();
                    return View("~/Views/Admin/Exercise/Create.cshtml", viewModel);
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<ExerciseDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiResponse?.Code != "1000")
                {
                    ViewBag.Message = apiResponse?.Result?.ToString() ?? "API error.";
                    ViewBag.MessageType = "error";

                    viewModel.Categories = await GetCategoriesAsync();
                    viewModel.MuscleGroups = await GetMuscleGroupsAsync();
                    return View("~/Views/Admin/Exercise/Create.cshtml", viewModel);
                }

                ViewBag.Message = "Exercise added successfully.";
                ViewBag.MessageType = "success";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Message = "System error: " + ex.Message;
                ViewBag.MessageType = "error";

                viewModel.Categories = await GetCategoriesAsync();
                viewModel.MuscleGroups = await GetMuscleGroupsAsync();
                return View("~/Views/Admin/Exercise/Create.cshtml", viewModel);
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
                var response = await _httpClient.GetAsync($"{_apiUrl}/Exercises/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to retrieve exercise with ID {ID}. Status: {Status}", id, response.StatusCode);
                    ViewBag.Message = "Error retrieving exercise information.";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(Index));
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<ExerciseDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiResponse?.Code != "1000" || apiResponse.Result == null)
                {
                    _logger.LogWarning("Exercise with ID {ID} not found or invalid response.", id);
                    ViewBag.Message = "Exercise does not exist.";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(Index));
                }

                var exercise = apiResponse.Result;
                _logger.LogInformation("Retrieved exercise with ID {ID}, Name: {Name}, Video: {Video}", exercise.ID, exercise.Name, exercise.Video);

                var categories = await GetCategoriesAsync();
                if (!categories.Any())
                {
                    ViewBag.Message = "Error retrieving category list.";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(Index));
                }

                var muscleGroups = await GetMuscleGroupsAsync();
                if (!muscleGroups.Any())
                {
                    ViewBag.Message = "Error retrieving muscle group list.";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(Index));
                }

                var viewModel = new ExerciseCreateViewModel
                {
                    Exercise = new ExerciseSimpleDTO
                    {
                        ID = exercise.ID,
                        Name = exercise.Name,
                        CategoryID = exercise.CategoryID,
                        Video = exercise.Video, // Ensure video is assigned
                        Description = exercise.Description,
                        Difficulty_level = exercise.Difficulty_level,
                        Status = exercise.Status,
                        MuscleGroupIDs = exercise.ExerciseMuscles?.Select(em => em.MuscleID).ToList() ?? new List<int>(),
                        ExerciseDetails = exercise.ExerciseDetails ?? new List<ExerciseDetailCreateOrUpdateDTO>()
                    },
                    Categories = categories,
                    MuscleGroups = muscleGroups
                };

                return View("~/Views/Admin/Exercise/Edit.cshtml", viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving exercise with ID {ID}", id);
                ViewBag.Message = "System error: " + ex.Message;
                ViewBag.MessageType = "error";
                return RedirectToAction(nameof(Index));
            }
        }

        // Handle editing
        [HttpPost]
        public async Task<IActionResult> Edit(int id, ExerciseCreateViewModel viewModel, List<IFormFile>? ExerciseDetailImages)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Authentication"); // Redirect to login
            }

            // Log for debugging
            _logger.LogInformation("Edit POST: Route ID: {RouteID}, ViewModel Exercise ID: {ViewModelID}, Current Video: {Video}, VideoFile: {VideoFile}",
                id, viewModel.Exercise?.ID, viewModel.Exercise?.Video, viewModel.VideoFile?.FileName);

            // Check viewModel.Exercise
            if (viewModel.Exercise == null)
            {
                ViewBag.Message = "Invalid exercise data.";
                ViewBag.MessageType = "error";
                viewModel.Categories = await GetCategoriesAsync();
                viewModel.MuscleGroups = await GetMuscleGroupsAsync();
                return View("~/Views/Admin/Exercise/Edit.cshtml", viewModel);
            }

            // Use ID from route if mismatched
            if (id != viewModel.Exercise.ID)
            {
                _logger.LogWarning("ID mismatch: Route ID {RouteID} does not match ViewModel ID {ViewModelID}. Using Route ID.", id, viewModel.Exercise.ID);
                viewModel.Exercise.ID = id;
            }

            // Remove video validation since it is optional
            ModelState.Remove("Exercise.Video");

            // Validate ExerciseDetails
            if (viewModel.Exercise.ExerciseDetails == null || !viewModel.Exercise.ExerciseDetails.Any())
            {
                ModelState.AddModelError("Exercise.ExerciseDetails", "At least one exercise step is required.");
            }
            else
            {
                var descriptions = viewModel.Exercise.ExerciseDetails
                    .Select(d => d.Description?.Trim().ToLower())
                    .Where(d => !string.IsNullOrWhiteSpace(d))
                    .ToList();
                if (descriptions.Count != viewModel.Exercise.ExerciseDetails.Count)
                {
                    ModelState.AddModelError("Exercise.ExerciseDetails", "Step descriptions cannot be empty.");
                }
                else if (descriptions.Distinct().Count() != descriptions.Count)
                {
                    ModelState.AddModelError("Exercise.ExerciseDetails", "Duplicate step descriptions found.");
                }
            }

            // Retrieve current exercise information from API to retain old img values
            ExerciseDTO currentExercise = null;
            try
            {
                var currentExerciseResponse = await _httpClient.GetAsync($"{_apiUrl}/Exercises/{id}");
                if (currentExerciseResponse.IsSuccessStatusCode)
                {
                    var json = await currentExerciseResponse.Content.ReadAsStringAsync();
                    var apiResponse = JsonSerializer.Deserialize<APIResponse<ExerciseDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (apiResponse?.Code == "1000" && apiResponse.Result != null)
                    {
                        currentExercise = apiResponse.Result;
                        _logger.LogInformation("Retrieved current exercise information: ID {ID}, Name: {Name}", id, currentExercise.Name);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Unable to retrieve current exercise information for ID {ID}", id);
            }

            // Handle video upload if provided
            if (viewModel.VideoFile != null && viewModel.VideoFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "videos/exercises");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var allowedExtensions = new[] { ".mp4", ".avi", ".mov", ".wmv" };
                var extension = Path.GetExtension(viewModel.VideoFile.FileName).ToLowerInvariant();
                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError("VideoFile", "Only video formats (.mp4, .avi, .mov, .wmv) are accepted.");
                    viewModel.Categories = await GetCategoriesAsync();
                    viewModel.MuscleGroups = await GetMuscleGroupsAsync();
                    return View("~/Views/Admin/Exercise/Edit.cshtml", viewModel);
                }

                if (viewModel.VideoFile.Length > 50 * 1024 * 1024)
                {
                    ModelState.AddModelError("VideoFile", "File size must not exceed 50MB.");
                    viewModel.Categories = await GetCategoriesAsync();
                    viewModel.MuscleGroups = await GetMuscleGroupsAsync();
                    return View("~/Views/Admin/Exercise/Edit.cshtml", viewModel);
                }

                var fileName = Guid.NewGuid().ToString() + extension;
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await viewModel.VideoFile.CopyToAsync(stream);
                }

                viewModel.Exercise.Video = $"/videos/exercises/{fileName}";
                _logger.LogInformation("Uploaded new video: {VideoPath}", viewModel.Exercise.Video);
            }
            else
            {
                // Retain current video if no new video is uploaded
                if (string.IsNullOrEmpty(viewModel.Exercise.Video) && currentExercise != null)
                {
                    viewModel.Exercise.Video = currentExercise.Video;
                    _logger.LogInformation("Retained current video: {Video}", viewModel.Exercise.Video);
                }
            }

            // Handle upload of step images for ExerciseDetails
            if (ExerciseDetailImages != null && ExerciseDetailImages.Count > 0)
            {
                var imgFolder = Path.Combine(_webHostEnvironment.WebRootPath, "img/exercise-steps");
                if (!Directory.Exists(imgFolder))
                {
                    Directory.CreateDirectory(imgFolder);
                }

                for (int i = 0; i < ExerciseDetailImages.Count && i < viewModel.Exercise.ExerciseDetails.Count; i++)
                {
                    var file = ExerciseDetailImages[i];
                    if (file != null && file.Length > 0)
                    {
                        var allowedImageExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                        if (!allowedImageExtensions.Contains(extension))
                        {
                            ModelState.AddModelError($"ExerciseDetailImages[{i}]", "Only image formats (.jpg, .jpeg, .png, .gif) are accepted.");
                            viewModel.Categories = await GetCategoriesAsync();
                            viewModel.MuscleGroups = await GetMuscleGroupsAsync();
                            return View("~/Views/Admin/Exercise/Edit.cshtml", viewModel);
                        }

                        if (file.Length > 5 * 1024 * 1024)
                        {
                            ModelState.AddModelError($"ExerciseDetailImages[{i}]", "Image size must not exceed 5MB.");
                            viewModel.Categories = await GetCategoriesAsync();
                            viewModel.MuscleGroups = await GetMuscleGroupsAsync();
                            return View("~/Views/Admin/Exercise/Edit.cshtml", viewModel);
                        }

                        var fileName = Guid.NewGuid() + extension;
                        var filePath = Path.Combine(imgFolder, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        // Assign new image path
                        viewModel.Exercise.ExerciseDetails[i].img = $"/img/exercise-steps/{fileName}";
                        _logger.LogInformation("Uploaded new image for step {Index}: {ImgPath}", i, viewModel.Exercise.ExerciseDetails[i].img);
                    }
                }
            }

            // Retain current images if no new images are uploaded
            if (currentExercise != null && currentExercise.ExerciseDetails != null)
            {
                for (int i = 0; i < viewModel.Exercise.ExerciseDetails.Count; i++)
                {
                    if (string.IsNullOrWhiteSpace(viewModel.Exercise.ExerciseDetails[i].img))
                    {
                        var matchingDetail = currentExercise.ExerciseDetails.FirstOrDefault(d =>
                            d.Description?.Trim().ToLower() == viewModel.Exercise.ExerciseDetails[i].Description?.Trim().ToLower());
                        if (matchingDetail != null)
                        {
                            viewModel.Exercise.ExerciseDetails[i].img = matchingDetail.img;
                            _logger.LogInformation("Retained current image for step {Index}: {Img}", i, matchingDetail.img);
                        }
                    }
                }
            }

            // Validate ModelState
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid ModelState: {Errors}", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                viewModel.Categories = await GetCategoriesAsync();
                viewModel.MuscleGroups = await GetMuscleGroupsAsync();
                return View("~/Views/Admin/Exercise/Edit.cshtml", viewModel);
            }

            try
            {
                var exerciseDto = viewModel.Exercise;
                var json = JsonSerializer.Serialize(exerciseDto);
                _logger.LogInformation("Sending PUT request with JSON: {Json}", json);
                var jsonContent = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"{_apiUrl}/Exercises/{id}", jsonContent);

                if (!response.IsSuccessStatusCode)
                {
                    var errorJson = await response.Content.ReadAsStringAsync();
                    var errorResponse = JsonSerializer.Deserialize<APIResponse<string>>(errorJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    ViewBag.Message = errorResponse?.Result ?? "Error updating exercise.";
                    ViewBag.MessageType = "error";
                    viewModel.Categories = await GetCategoriesAsync();
                    viewModel.MuscleGroups = await GetMuscleGroupsAsync();
                    return View("~/Views/Admin/Exercise/Edit.cshtml", viewModel);
                }

                var jsonResponse = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<ExerciseDTO>>(jsonResponse, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiResponse?.Code != "1000")
                {
                    ViewBag.Message = apiResponse?.Result?.ToString() ?? "API error.";
                    ViewBag.MessageType = "error";
                    viewModel.Categories = await GetCategoriesAsync();
                    viewModel.MuscleGroups = await GetMuscleGroupsAsync();
                    return View("~/Views/Admin/Exercise/Edit.cshtml", viewModel);
                }

                ViewBag.Message = "Exercise updated successfully.";
                ViewBag.MessageType = "success";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating exercise with ID {ID}", id);
                ViewBag.Message = "System error: " + ex.Message;
                ViewBag.MessageType = "error";
                viewModel.Categories = await GetCategoriesAsync();
                viewModel.MuscleGroups = await GetMuscleGroupsAsync();
                return View("~/Views/Admin/Exercise/Edit.cshtml", viewModel);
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


        // Phương thức hỗ trợ để lấy danh sách nhóm cơ
        private async Task<List<SelectListItem>> GetMuscleGroupsAsync()
        {
            var response = await _httpClient.GetAsync($"{_apiUrl}/MuscleGroups");
            if (!response.IsSuccessStatusCode) return new List<SelectListItem>();

            var json = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<APIResponse<List<MuscleGroupDTO>>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (apiResponse?.Code != "1000") return new List<SelectListItem>();

            return apiResponse.Result.Select(m => new SelectListItem
            {
                Value = m.ID.ToString(),
                Text = m.Name
            }).ToList();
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
                var response = await _httpClient.DeleteAsync($"{_apiUrl}/Exercises/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Error deleting exercise.";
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

        // Display exercise details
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
                var response = await _httpClient.GetAsync($"{_apiUrl}/Exercises/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Error retrieving exercise information.";
                    ViewBag.MessageType = "error";
                    return View("~/Views/Admin/Exercise/Details.cshtml", new ExerciseDTO());
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<ExerciseDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiResponse?.Code != "1000" || apiResponse.Result == null)
                {
                    ViewBag.Message = "Exercise does not exist.";
                    ViewBag.MessageType = "error";
                    return View("~/Views/Admin/Exercise/Details.cshtml", new ExerciseDTO());
                }

                var exercise = apiResponse.Result;

                if (!string.IsNullOrEmpty(exercise.Video) && !exercise.Video.StartsWith("/"))
                {
                    exercise.Video = $"/{exercise.Video.TrimStart('/')}";
                }

                return View("~/Views/Admin/Exercise/Details.cshtml", exercise);
            }
            catch (Exception ex)
            {
                ViewBag.Message = "System error: " + ex.Message;
                ViewBag.MessageType = "error";
                return View("~/Views/Admin/Exercise/Details.cshtml", new ExerciseDTO());
            }
        }
    }
}