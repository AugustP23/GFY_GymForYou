using ClosedXML.Excel;
using GFY_GymForYou.HttpResponse;
using GFY_GymForYou.Models;
using GFY_GymForYou.Models.DTOs;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Mvc;
using MimeKit;
using Newtonsoft.Json;
using System.Text;
using System.Text.Json;
using System.Web;
using X.PagedList.Extensions;
using static System.Net.WebRequestMethods;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace GFY_GymForYou.Controllers.Trainers
{
    public class TrainersController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl;

        public TrainersController(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _apiUrl = configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5214/apigateway";
        }

        public async Task<IActionResult> ListTrainers([FromQuery] string query = null, [FromQuery] int page = 1)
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
                // Determine the API endpoint based on whether a query is provided
                string apiEndpoint = string.IsNullOrWhiteSpace(query)
                    ? $"{_apiUrl}/Trainers"
                    : $"{_apiUrl}/Trainers/search?query={Uri.EscapeDataString(query)}";

                var response = await _httpClient.GetAsync(apiEndpoint);
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Error retrieving trainers list.";
                    ViewBag.MessageType = "error";
                    return View(new List<TrainerDTO>());
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = System.Text.Json.JsonSerializer.Deserialize<APIResponse<List<TrainerDTO>>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiResponse?.Code != "1000")
                {
                    ViewBag.Message = "API error: " + (apiResponse?.Result?.ToString() ?? "Unknown");
                    ViewBag.MessageType = "error";
                    return View(new List<TrainerDTO>());
                }

                var trainers = apiResponse.Result ?? new List<TrainerDTO>();

                // Adjust image URLs
                foreach (var trainer in trainers)
                {
                    if (!string.IsNullOrEmpty(trainer.AvatarUrl) && !trainer.AvatarUrl.StartsWith("http"))
                    {
                        trainer.AvatarUrl = $"http://localhost:5002/{trainer.AvatarUrl.TrimStart('/')}";
                    }
                }

                // Pagination logic
                const int pageSize = 8;
                int totalItems = trainers.Count;
                int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
                page = Math.Max(1, page); // Ensure page is at least 1
                page = Math.Min(page, totalPages > 0 ? totalPages : 1); // Ensure page doesn't exceed total pages

                var paginatedTrainers = trainers
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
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
                        var cartApi = System.Text.Json.JsonSerializer.Deserialize<APIResponse<int>>(cartJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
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


                // Pass pagination info to the view
                ViewBag.Query = query;
                ViewBag.CurrentPage = page;
                ViewBag.TotalPages = totalPages;
                ViewBag.TotalItems = totalItems;
                ViewBag.PageSize = pageSize;

                return View(paginatedTrainers);
            }
            catch (Exception ex)
            {
                ViewBag.Message = "System error: " + ex.Message;
                ViewBag.MessageType = "error";
                return View(new List<TrainerDTO>());
            }
        }

        public async Task<IActionResult> IntroduceTrainer(int id)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            // Fetch trainer info
            var response = await _httpClient.GetAsync($"{_apiUrl}/Trainers/{id}");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Message = "Trainer not found.";
                return View("IntroduceTrainer", new TrainerDTO());
            }

            var json = await response.Content.ReadAsStringAsync();
            var apiResponse = System.Text.Json.JsonSerializer.Deserialize<APIResponse<TrainerDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (apiResponse?.Code != "1000")
            {
                ViewBag.Message = "API error.";
                return View("IntroduceTrainer", new TrainerDTO());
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
                    var cartApi = System.Text.Json.JsonSerializer.Deserialize<APIResponse<int>>(cartJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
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

            var trainer = apiResponse.Result;

            if (trainer == null)
            {
                ViewBag.Message = "Trainer data is missing.";
                return View("IntroduceTrainer", new TrainerDTO());
            }

            // Format avatar
            if (!string.IsNullOrEmpty(trainer.AvatarUrl) && !trainer.AvatarUrl.StartsWith("http"))
            {
                trainer.AvatarUrl = $"http://localhost:5002/{trainer.AvatarUrl.TrimStart('/')}";
            }

            // ✅ Gọi thêm API để lấy blogs theo AccountID
            if (trainer.AccountID != 0)

            // 👈 thêm điều kiện này
            {
                var blogResponse = await _httpClient.GetAsync($"{_apiUrl}/Blogs/GetByAccountId/{trainer.AccountID}");
                if (blogResponse.IsSuccessStatusCode)
                {
                    var blogJson = await blogResponse.Content.ReadAsStringAsync();
                    var blogApiResponse = System.Text.Json.JsonSerializer.Deserialize<APIResponse<List<BlogDTO>>>(blogJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (blogApiResponse?.Code == "1000" && blogApiResponse.Result != null)
                    {
                        trainer.Blogs = blogApiResponse.Result;
                    }
                }
            }
            else
            {
                trainer.Blogs = new List<BlogDTO>(); // Đảm bảo không null
            }


            // Sau khi lấy được trainer
            var ratingResponse = await _httpClient.GetAsync($"{_apiUrl}/Ratings/Average/{trainer.ID}");
            if (ratingResponse.IsSuccessStatusCode)
            {
                var ratingJson = await ratingResponse.Content.ReadAsStringAsync();
                var ratingObj = System.Text.Json.JsonSerializer.Deserialize<AverageRatingResult>(
                    ratingJson,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                if (ratingObj != null)
                {
                    trainer.AverageStarRating = ratingObj.AverageRating;
                }
            }
            // Gọi API lấy số lượng người đã "surprise" Trainer
            try
            {
                var surpriseCountResponse = await _httpClient.GetAsync($"{_apiUrl}/Surprise/{trainer.ID}/usercount");
                if (surpriseCountResponse.IsSuccessStatusCode)
                {
                    var surpriseCountJson = await surpriseCountResponse.Content.ReadAsStringAsync();
                    var surpriseCountApi = System.Text.Json.JsonSerializer.Deserialize<APIResponse<int>>(surpriseCountJson, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    ViewBag.SurpriseCount = surpriseCountApi?.Result ?? 0;
                }
                else
                {
                    ViewBag.SurpriseCount = 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi lấy số lượng người surprise: " + ex.Message);
                ViewBag.SurpriseCount = 0;
            }


            string accountIdStr = HttpContext.Session.GetString("AccountID");
            if (int.TryParse(accountIdStr, out int accountID) && accountID > 0)
            {
                var surpriseResponse = await _httpClient.GetAsync($"{_apiUrl}/Surprise/search?accountId={accountID}&trainerPTID={trainer.ID}");
                if (surpriseResponse.IsSuccessStatusCode)
                {
                    var surpriseJson = await surpriseResponse.Content.ReadAsStringAsync();
                    var surpriseApi = System.Text.Json.JsonSerializer.Deserialize<APIResponse<List<GFY_GymForYou.Models.DTOs.SurpriseDto>>>(surpriseJson, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    var surprise = surpriseApi?.Result?.FirstOrDefault();
                    if (surprise != null)
                    {
                        ViewBag.HasSurprise = true;
                        ViewBag.SurpriseStatus = surprise.Status; // Lưu trạng thái
                    }
                    else
                    {
                        ViewBag.HasSurprise = false;
                        ViewBag.SurpriseStatus = null;
                    }
                }
                else
                {
                    ViewBag.HasSurprise = false;
                    ViewBag.SurpriseStatus = null;
                }
            }
            else
            {
                ViewBag.HasSurprise = false;
                ViewBag.SurpriseStatus = null;
            }

            bool canRate = false;
            if (int.TryParse(accountIdStr, out int accId) && accId > 0)
            {
                var bookingCheckResponse = await _httpClient.GetAsync($"{_apiUrl}/TrainerBooking/CheckConfirmedBooking?trainerId={trainer.ID}&accountId={accId}");

                if (bookingCheckResponse.IsSuccessStatusCode)
                {
                    var bookingCheckJson = await bookingCheckResponse.Content.ReadAsStringAsync();
                    var bookingCheckResult = System.Text.Json.JsonSerializer.Deserialize<APIResponse<bool>>(bookingCheckJson, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (bookingCheckResult?.Code == "1000" && bookingCheckResult.Result == true)
                    {
                        canRate = true;
                    }
                }
            }

            ViewBag.CanRate = canRate;


            return View("IntroduceTrainer", trainer);

        }

        [HttpPost]
        public async Task<IActionResult> SubmitRating(int trainerPTID, int customerAccountID, int starRating)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            if (starRating < 1 || starRating > 5)
            {
                TempData["RatingMessage"] = "Invalid rating value.";
                return RedirectToAction("IntroduceTrainer", new { id = trainerPTID });
            }

            var ratingDto = new RatingDTO
            {
                TrainerPTID = trainerPTID,
                CustomerAccountID = customerAccountID,
                StarRating = starRating
            };

            try
            {
                var jsonContent = new StringContent(System.Text.Json.JsonSerializer.Serialize(ratingDto), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{_apiUrl}/Ratings", jsonContent);

                if (response.IsSuccessStatusCode)
                {
                    TempData["RatingMessage"] = "Rating submitted successfully.";
                }
                else
                {
                    var errorText = await response.Content.ReadAsStringAsync();
                    TempData["RatingMessage"] = $"Failed to submit rating: {errorText}";
                }
            }
            catch (Exception ex)
            {
                TempData["RatingMessage"] = $"Error submitting rating: {ex.Message}";
            }

            return RedirectToAction("IntroduceTrainer", new { id = trainerPTID });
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
            var role = HttpContext.Session.GetString("RoleID");
            if (role == "2")
            {
                ViewBag.Message = "You can only edit your own information.";
                ViewBag.MessageType = "error";
                return RedirectToAction("ErrorPage", "Error");
            }

            ViewBag.TrainerId = role;
            // Get TrainerID from session
            var trainerIdStr = HttpContext.Session.GetString("TrainerID");
            if (string.IsNullOrEmpty(trainerIdStr) || trainerIdStr == "0" || !int.TryParse(trainerIdStr, out int sessionTrainerId))
            {
                ViewBag.Message = "You do not have access or are not logged in as a trainer.";
                ViewBag.MessageType = "error";
                return RedirectToAction("Login", "Authentication");
            }

            // Check access permission
            if (sessionTrainerId != id)
            {
                ViewBag.Message = "You can only edit your own information.";
                ViewBag.MessageType = "error";
                return RedirectToAction("ErrorPage", "Error");
            }

            try
            {
                var response = await _httpClient.GetAsync($"{_apiUrl}/Trainers/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = $"Trainer with ID {id} not found.";
                    ViewBag.MessageType = "error";
                    return View(new TrainerUpdateDTO());
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = System.Text.Json.JsonSerializer.Deserialize<APIResponse<TrainerDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiResponse?.Code != "1000")
                {
                    ViewBag.Message = "API error while retrieving trainer information: " + (apiResponse?.Result?.ToString() ?? "Unknown");
                    ViewBag.MessageType = "error";
                    return View(new TrainerUpdateDTO());
                }

                var trainer = apiResponse.Result;
                var trainerUpdate = new TrainerUpdateDTO
                {
                    ID = trainer.ID,
                    Name = trainer.Name,
                    Experience = trainer.Experience,
                    Workplace = trainer.Workplace,
                    CategoryPT = trainer.CategoryPT,
                    Status = trainer.Status,
                    Bio = trainer.Bio,
                    Height = trainer.Height,
                    Weight = trainer.Weight,
                    Achievements = trainer.Achievements ?? new List<string>(),
                    AccountID = trainer.AccountID,
                    AvatarUrl = !string.IsNullOrEmpty(trainer.AvatarUrl) && !trainer.AvatarUrl.StartsWith("http")
                        ? $"http://localhost:5002/{trainer.AvatarUrl.TrimStart('/')}"
                        : trainer.AvatarUrl
                };

                Console.WriteLine($"TrainerUpdateDTO: ID={trainerUpdate.ID}, Name={trainerUpdate.Name}, AvatarUrl={trainerUpdate.AvatarUrl}");
                return View(trainerUpdate);
            }
            catch (HttpRequestException ex)
            {
                ViewBag.Message = "Error connecting to API: " + ex.Message;
                ViewBag.MessageType = "error";
                return View(new TrainerUpdateDTO());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in Edit GET: {ex.Message}");
                ViewBag.Message = "System error: " + ex.Message;
                ViewBag.MessageType = "error";
                return View(new TrainerUpdateDTO());
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [FromForm] TrainerUpdateDTO trainerUpdate)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            // Get TrainerID from session
            var trainerIdStr = HttpContext.Session.GetString("TrainerID");
            if (string.IsNullOrEmpty(trainerIdStr) || trainerIdStr == "0" || !int.TryParse(trainerIdStr, out int sessionTrainerId))
            {
                ViewBag.Message = "You do not have access or are not logged in as a trainer.";
                ViewBag.MessageType = "error";
                return RedirectToAction("Login", "Authentication");
            }

            // Check access permission
            if (sessionTrainerId != id || id != trainerUpdate.ID)
            {
                ViewBag.Message = "You can only edit your own information or the ID does not match.";
                ViewBag.MessageType = "error";
                return View(trainerUpdate);
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Message = string.Join(", ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));
                ViewBag.MessageType = "error";
                return View(trainerUpdate);
            }

            try
            {
                // Fetch old data before updating
                TrainerDTO oldTrainer = null;
                var oldResponse = await _httpClient.GetAsync($"{_apiUrl}/Trainers/{id}");
                if (oldResponse.IsSuccessStatusCode)
                {
                    var oldJson = await oldResponse.Content.ReadAsStringAsync();
                    var oldApiResponse = System.Text.Json.JsonSerializer.Deserialize<APIResponse<TrainerDTO>>(oldJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (oldApiResponse?.Code == "1000")
                    {
                        oldTrainer = oldApiResponse.Result;
                    }
                }

                if (oldTrainer == null)
                {
                    ViewBag.Message = "Unable to retrieve old data for comparison.";
                    ViewBag.MessageType = "warning";
                }

                // Prepare data to send to API
                using (var formContent = new MultipartFormDataContent())
                {
                    formContent.Add(new StringContent(trainerUpdate.ID.ToString()), "ID");
                    formContent.Add(new StringContent(trainerUpdate.Name ?? ""), "Name");
                    formContent.Add(new StringContent(trainerUpdate.Experience ?? ""), "Experience");
                    formContent.Add(new StringContent(trainerUpdate.Workplace ?? ""), "Workplace");
                    formContent.Add(new StringContent(trainerUpdate.CategoryPT ?? ""), "CategoryPT");
                    formContent.Add(new StringContent(trainerUpdate.Status ?? ""), "Status");
                    formContent.Add(new StringContent(trainerUpdate.Bio ?? ""), "Bio");
                    formContent.Add(new StringContent(trainerUpdate.Height.ToString()), "Height");
                    formContent.Add(new StringContent(trainerUpdate.Weight.ToString()), "Weight");
                    for (int i = 0; i < trainerUpdate.Achievements.Count; i++)
                    {
                        formContent.Add(new StringContent(trainerUpdate.Achievements[i] ?? ""), $"Achievements[{i}]");
                    }
                    formContent.Add(new StringContent(trainerUpdate.AccountID.ToString()), "AccountID");

                    // Handle image
                    if (trainerUpdate.AvatarFile != null && trainerUpdate.AvatarFile.Length > 0)
                    {
                        var allowedTypes = new[] { ".jpg", ".jpeg", ".png" };
                        var fileExtension = Path.GetExtension(trainerUpdate.AvatarFile.FileName).ToLower();
                        if (!allowedTypes.Contains(fileExtension))
                        {
                            ViewBag.Message = "Only image files with .jpg, .jpeg, or .png formats are accepted.";
                            ViewBag.MessageType = "error";
                            return View(trainerUpdate);
                        }

                        formContent.Add(new StreamContent(trainerUpdate.AvatarFile.OpenReadStream()),
                            "AvatarFile", trainerUpdate.AvatarFile.FileName);
                        formContent.Add(new StringContent(trainerUpdate.AvatarUrl ?? ""), "AvatarUrl");
                    }
                    else
                    {
                        // If no new file, keep current AvatarUrl and send dummy file
                        trainerUpdate.AvatarUrl = oldTrainer?.AvatarUrl ?? trainerUpdate.AvatarUrl;
                        formContent.Add(new StringContent(trainerUpdate.AvatarUrl ?? ""), "AvatarUrl");

                        // Create dummy file to avoid API validation error
                        var dummyFileContent = new ByteArrayContent(new byte[0]);
                        formContent.Add(dummyFileContent, "AvatarFile", "dummy.txt");
                    }

                    var response = await _httpClient.PutAsync($"{_apiUrl}/Trainers/{id}", formContent);
                    if (!response.IsSuccessStatusCode)
                    {
                        var errorContent = await response.Content.ReadAsStringAsync();
                        ViewBag.Message = $"Error updating trainer: {errorContent}";
                        ViewBag.MessageType = "error";
                        return View(trainerUpdate);
                    }

                    var json = await response.Content.ReadAsStringAsync();
                    var apiResponse = System.Text.Json.JsonSerializer.Deserialize<APIResponse<TrainerUpdateDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (apiResponse?.Code != "1000")
                    {
                        ViewBag.Message = "API error: " + (apiResponse?.Result?.ToString() ?? "Unknown");
                        ViewBag.MessageType = "error";
                        return View(trainerUpdate);
                    }

                    // Send email notification with old and new data
                    if (oldTrainer != null)
                    {
                        await SendEditNotificationEmail(oldTrainer, trainerUpdate);
                    }



                    // ✅ Replace ViewBag with TempData
                    TempData["ToastMessage"] = "Trainer updated successfully.";
                    TempData["ToastType"] = "success";
                    return RedirectToAction("TrainerProfile", "Profile", new { id = trainerUpdate.ID });



                }
            }
            catch (HttpRequestException ex)
            {
                ViewBag.Message = "Error connecting to API: " + ex.Message;
                ViewBag.MessageType = "error";
                return View(trainerUpdate);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in Edit POST: {ex.Message}");
                ViewBag.Message = "System error: " + ex.Message;
                ViewBag.MessageType = "error";
                return View(trainerUpdate);
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            var trainerCreate = new TrainerCreateDTO
            {
                Status = "InActive"
            };
            string accountIdStr = HttpContext.Session.GetString("AccountID");
            if (!string.IsNullOrEmpty(accountIdStr) && int.TryParse(accountIdStr, out int accountId))
            {
                trainerCreate.AccountID = accountId;
            }
            else
            {
                return RedirectToAction("Login", "Authentication");
            }
            return View(trainerCreate);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TrainerCreateDTO trainerCreate)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            // Get AccountID from session
            string accountIdStr = HttpContext.Session.GetString("AccountID");
            if (!string.IsNullOrEmpty(accountIdStr) && int.TryParse(accountIdStr, out int accountId))
            {
                trainerCreate.AccountID = accountId;
            }
            else
            {
                ViewBag.Message = "Login information not found. Please log in again.";
                ViewBag.MessageType = "error";
                return View(trainerCreate);
            }

            trainerCreate.Status = "InActive";

            // Validation for Achievements
            if (trainerCreate.Achievements == null || !trainerCreate.Achievements.Any())
            {
                ModelState.AddModelError("Achievements", "Please enter at least one achievement.");
            }
            else
            {
                foreach (var achievement in trainerCreate.Achievements)
                {
                    if (achievement.Length > 200)
                    {
                        ModelState.AddModelError("Achievements", $"Achievement '{achievement}' exceeds 200 characters.");
                    }
                }
            }
            if (trainerCreate.AvatarFile == null)
            {
                ViewBag.Message = "AvatarFile is null at controller.";
                ViewBag.MessageType = "error";

                // DEBUG: thử lấy từ Request.Form.Files cũng được
                var fileFromRequest = Request.Form.Files["AvatarFile"];
                if (fileFromRequest == null)
                {
                    ViewBag.Message += " No file in Request.Form.Files either.";
                }

                return View(trainerCreate);
            }

            // Validation for AvatarFile
            if (trainerCreate.AvatarFile != null)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                var extension = Path.GetExtension(trainerCreate.AvatarFile.FileName).ToLower();
                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError("AvatarFile", "Only image files with .jpg, .jpeg, or .png formats are accepted.");
                }
                if (trainerCreate.AvatarFile.Length > 5 * 1024 * 1024) // 5MB
                {
                    ModelState.AddModelError("AvatarFile", "File size must not exceed 5MB.");
                }
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Message = "Invalid data.";
                ViewBag.MessageType = "error";
                return View(trainerCreate);
            }

            try
            {
                // Create multipart/form-data content to send both data and file
                using (var formContent = new MultipartFormDataContent())
                {
                    // Add text fields
                    formContent.Add(new StringContent(trainerCreate.Name ?? ""), "Name");
                    formContent.Add(new StringContent(trainerCreate.AccountID.ToString()), "AccountID");
                    formContent.Add(new StringContent(trainerCreate.Experience ?? ""), "Experience");
                    formContent.Add(new StringContent(trainerCreate.Workplace ?? ""), "Workplace");
                    formContent.Add(new StringContent(trainerCreate.CategoryPT ?? ""), "CategoryPT");
                    formContent.Add(new StringContent(trainerCreate.Status ?? ""), "Status");
                    formContent.Add(new StringContent(trainerCreate.Bio ?? ""), "Bio");
                    formContent.Add(new StringContent(trainerCreate.Height.ToString()), "Height");
                    formContent.Add(new StringContent(trainerCreate.Weight.ToString()), "Weight");

                    // Add Achievements as a list
                    if (trainerCreate.Achievements != null)
                    {
                        foreach (var achievement in trainerCreate.Achievements)
                        {
                            formContent.Add(new StringContent(achievement), "Achievements");
                        }
                    }

                    // Add image file if present
                    if (trainerCreate.AvatarFile != null)
                    {
                        var stream = trainerCreate.AvatarFile.OpenReadStream();
                        var streamContent = new StreamContent(stream);
                        streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(trainerCreate.AvatarFile.ContentType);
                        formContent.Add(streamContent, "AvatarFile", trainerCreate.AvatarFile.FileName);
                    }

                    var response = await _httpClient.PostAsync($"{_apiUrl}/Trainers", formContent);
                    if (!response.IsSuccessStatusCode)
                    {
                        ViewBag.Message = "Error sending data to API.";
                        ViewBag.MessageType = "error";
                        return View(trainerCreate);
                    }

                    var responseJson = await response.Content.ReadAsStringAsync();
                    var apiResponse = System.Text.Json.JsonSerializer.Deserialize<APIResponse<object>>(responseJson, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (apiResponse?.Code != "1000")
                    {
                        ViewBag.Message = "API error: " + (apiResponse?.Result?.ToString() ?? "Unknown");
                        ViewBag.MessageType = "error";
                        return View(trainerCreate);
                    }

                    // Send notification email
                    await SendNotificationEmail(trainerCreate);

                    TempData["Message"] = "Trainer created successfully. We will review and send you the results.";
                    TempData["MessageType"] = "success";
                    return RedirectToAction("ListTrainers");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Message = "System error: " + ex.Message;
                ViewBag.MessageType = "error";
                return View(trainerCreate);
            }
        }

        private async Task SendNotificationEmail(TrainerCreateDTO trainer)
        {
            try
            {
                var userInfoJson = HttpContext.Session.GetString("UserInfo");
                string userEmail = "unknown@example.com"; // Default if not found
                if (!string.IsNullOrEmpty(userInfoJson))
                {
                    var userInfo = System.Text.Json.JsonSerializer.Deserialize<AccountDTO>(userInfoJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    userEmail = userInfo?.Mail ?? userEmail;
                    if (string.IsNullOrEmpty(userEmail))
                    {
                        Console.WriteLine("User email is null or empty in UserInfo.");
                    }
                }
                else
                {
                    Console.WriteLine("UserInfo session is null or empty.");
                }

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("GymForYou GFY", "gymforyou.company@gmail.com"));
                message.ReplyTo.Add(new MailboxAddress("GymForYou User", userEmail));
                message.To.Add(new MailboxAddress("GymForYou Admin", "gymforyou.company@gmail.com"));
                message.Subject = "Notification: New Trainer Created";

                var bodyBuilder = new BodyBuilder();
                bodyBuilder.HtmlBody = $@"
            <h2 style='color: #343a40;'>New Trainer Created</h2>
            <p>Hello Admin,</p>
            <p>A new trainer has been created by: {userEmail}</p>
            <table style='border-collapse: collapse; width: 100%; max-width: 600px; font-family: Arial, sans-serif;'>
                <tr style='background-color: #f8f9fa;'>
                    <th style='border: 1px solid #dee2e6; padding: 8px; text-align: left;'>Attribute</th>
                    <th style='border: 1px solid #dee2e6; padding: 8px; text-align: left;'>Value</th>
                </tr>
                <tr>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>Name</td>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>{trainer.Name}</td>
                </tr>
                <tr>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>Account ID</td>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>{trainer.AccountID}</td>
                </tr>
                <tr>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>Experience</td>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>{trainer.Experience}</td>
                </tr>
                <tr>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>Trainer Category</td>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>{trainer.CategoryPT}</td>
                </tr>
                <tr>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>Bio</td>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>{trainer.Bio}</td>
                </tr>
                <tr>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>Height</td>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>{trainer.Height} cm</td>
                </tr>
                <tr>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>Weight</td>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>{trainer.Weight} kg</td>
                </tr>
                <tr>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>Achievements</td>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>
                        <ul style='margin: 0; padding-left: 20px;'>
                            {(trainer.Achievements?.Any() == true ? string.Join("", trainer.Achievements.Select(a => $"<li>{a}</li>")) : "<li>No achievements</li>")}
                        </ul>
                    </td>
                </tr>
            </table>
            <p style='margin-top: 20px;'>Please review and confirm the information. Reply to this email to contact the creator.</p>
            <p style='margin-bottom: 20px;'>
                <a href='https://localhost:5001/' style='display: inline-block; padding: 10px 20px; background-color: #007bff; color: #ffffff; text-decoration: none; border-radius: 5px; font-family: Arial, sans-serif;'>Visit GymForYou</a>
            </p>
            <p>Best regards,<br>GymForYou Team</p>";

                message.Body = bodyBuilder.ToMessageBody();

                using (var client = new SmtpClient())
                {
                    await client.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
                    await client.AuthenticateAsync("gymforyou.company@gmail.com", "fwcr wpsk ustx bwhl"); // App password
                    await client.SendAsync(message);
                    await client.DisconnectAsync(true);
                }
            }
            catch (Exception ex)
            {
                // Log error but do not interrupt flow
                Console.WriteLine($"Error sending notification email: {ex.Message}");
            }
        }

        private async Task SendEditNotificationEmail(TrainerDTO oldTrainer, TrainerUpdateDTO trainerUpdate)
        {
            try
            {
                // Get user email from session
                var userInfoJson = HttpContext.Session.GetString("UserInfo");
                string userEmail = "unknown@example.com"; // Default if not found
                if (!string.IsNullOrEmpty(userInfoJson))
                {
                    var userInfo = System.Text.Json.JsonSerializer.Deserialize<AccountDTO>(userInfoJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    userEmail = userInfo?.Mail ?? userEmail;
                    if (string.IsNullOrEmpty(userEmail))
                    {
                        Console.WriteLine("User email is null or empty in UserInfo.");
                    }
                }
                else
                {
                    Console.WriteLine("UserInfo session is null or empty.");
                }

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("GymForYou GFY", "gymforyou.company@gmail.com"));
                message.ReplyTo.Add(new MailboxAddress("GymForYou User", userEmail));
                message.To.Add(new MailboxAddress("GymForYou Admin", "gymforyou.company@gmail.com"));
                message.Subject = "Notification: Trainer Information Updated";

                var bodyBuilder = new BodyBuilder();
                bodyBuilder.HtmlBody = $@"
            <h2 style='color: #343a40;'>Trainer Information Updated</h2>
            <p>Hello Admin,</p>
            <p>A trainer's information has been updated by: {userEmail}</p>
            <h3 style='color: #343a40;'>Comparison of Old and New Data</h3>
            <table style='border-collapse: collapse; width: 100%; max-width: 600px; font-family: Arial, sans-serif;'>
                <tr style='background-color: #f8f9fa;'>
                    <th style='border: 1px solid #dee2e6; padding: 8px; text-align: left;'>Attribute</th>
                    <th style='border: 1px solid #dee2e6; padding: 8px; text-align: left;'>Old Data</th>
                    <th style='border: 1px solid #dee2e6; padding: 8px; text-align: left;'>New Data</th>
                </tr>
                <tr>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>Name</td>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>{oldTrainer.Name}</td>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>{trainerUpdate.Name}</td>
                </tr>
                <tr>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>Account ID</td>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>{oldTrainer.AccountID}</td>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>{trainerUpdate.AccountID}</td>
                </tr>
                <tr>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>Experience</td>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>{oldTrainer.Experience}</td>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>{trainerUpdate.Experience}</td>
                </tr>
                <tr>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>Trainer Category</td>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>{oldTrainer.CategoryPT}</td>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>{trainerUpdate.CategoryPT}</td>
                </tr>
                <tr>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>Status</td>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>{oldTrainer.Status}</td>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>{trainerUpdate.Status}</td>
                </tr>
                <tr>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>Bio</td>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>{oldTrainer.Bio}</td>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>{trainerUpdate.Bio}</td>
                </tr>
                <tr>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>Height</td>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>{oldTrainer.Height} cm</td>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>{trainerUpdate.Height} cm</td>
                </tr>
                <tr>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>Weight</td>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>{oldTrainer.Weight} kg</td>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>{trainerUpdate.Weight} kg</td>
                </tr>
                <tr>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>Achievements</td>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>
                        <ul style='margin: 0; padding-left: 20px;'>
                            {(oldTrainer.Achievements?.Any() == true ? string.Join("", oldTrainer.Achievements.Select(a => $"<li>{a}</li>")) : "<li>No achievements</li>")}
                        </ul>
                    </td>
                    <td style='border: 1px solid #dee2e6; padding: 8px;'>
                        <ul style='margin: 0; padding-left: 20px;'>
                            {(trainerUpdate.Achievements?.Any() == true ? string.Join("", trainerUpdate.Achievements.Select(a => $"<li>{a}</li>")) : "<li>No achievements</li>")}
                        </ul>
                    </td>
                </tr>
            </table>
            <p style='margin-top: 20px;'>Please review and confirm the information. Reply to this email to contact the editor.</p>
            <p style='margin-bottom: 20px;'>
                <a href='https://localhost:5001/' style='display: inline-block; padding: 10px 20px; background-color: #007bff; color: #ffffff; text-decoration: none; border-radius: 5px; font-family: Arial, sans-serif;'>Visit GymForYou</a>
            </p>
            <p>Best regards,<br>GymForYou Team</p>";

                message.Body = bodyBuilder.ToMessageBody();

                using (var client = new SmtpClient())
                {
                    await client.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
                    await client.AuthenticateAsync("gymforyou.company@gmail.com", "fwcr wpsk ustx bwhl"); // App password
                    await client.SendAsync(message);
                    await client.DisconnectAsync(true);
                }
            }
            catch (Exception ex)
            {
                // Log error but do not interrupt flow
                Console.WriteLine($"Error sending update notification email: {ex.Message}");
            }
        }


        public async Task<IActionResult> FindTrainers(
 string? ward, string? district, string? province,
 string? searchTerm, int page = 1, [FromQuery] string query = null)
        {
            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");
            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
                return RedirectToAction("Login", "Authentication");

            var user = JsonConvert.DeserializeObject<AccountDTO>(userJson);

            bool isWardEmpty = string.IsNullOrWhiteSpace(ward);
            bool isDistrictEmpty = string.IsNullOrWhiteSpace(district);
            bool isProvinceEmpty = string.IsNullOrWhiteSpace(province);

            bool isAddressAllEmpty = isWardEmpty && isDistrictEmpty && isProvinceEmpty;
            bool isAddressIncomplete = !isAddressAllEmpty && (isWardEmpty || isDistrictEmpty || isProvinceEmpty);
            bool isSearchEmpty = string.IsNullOrWhiteSpace(searchTerm);

            if (isAddressIncomplete && isSearchEmpty)
            {
                ViewBag.Message = "Please fill in all 3 fields: Wards/Communes, Districts and Provinces/Cities.";
                ViewBag.MessageType = "danger";
                KeepInputs();
                return View(new List<TrainerDTO>().ToPagedList(1, 8));
            }

            string url;
            if (!isAddressAllEmpty && !isAddressIncomplete)
            {
                string city = $"{ward.Trim()}, {district.Trim()}, {province.Trim()}";
                url = $"{_apiUrl}/Account/trainers?city={Uri.EscapeDataString(city)}";
            }
            else
            {
                url = $"{_apiUrl}/Account/customer/{user.Id}/trainers";
            }

            var trainerList = new List<TrainerDTO>();
            try
            {
                var resp = await _httpClient.GetAsync(url);
                if (resp.IsSuccessStatusCode)
                {
                    var json = await resp.Content.ReadAsStringAsync();
                    var api = JsonConvert.DeserializeObject<APIResponse<List<TrainerDTO>>>(json);
                    trainerList = api?.Result ?? new();
                }
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Error retrieving trainers list: " + ex.Message;
                ViewBag.MessageType = "error";
                return View(new List<TrainerDTO>().ToPagedList(1, 8));
            }

            foreach (var t in trainerList)
            {
                if (!string.IsNullOrEmpty(t.AvatarUrl) && !t.AvatarUrl.StartsWith("http"))
                {
                    t.AvatarUrl = $"http://localhost:5002/{t.AvatarUrl.TrimStart('/')}";
                }
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                trainerList = trainerList.Where(t =>
                    (!string.IsNullOrEmpty(t.Name) && t.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(t.CategoryPT) && t.CategoryPT.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                ).ToList();
            }

            const int pageSize = 8;
            page = Math.Max(1, page);
            var pagedTrainers = trainerList.ToPagedList(page, pageSize);

            KeepInputs();
            ViewBag.CurrentPage = pagedTrainers.PageNumber;
            ViewBag.TotalPages = pagedTrainers.PageCount;
            ViewBag.TotalItems = pagedTrainers.TotalItemCount;
            ViewBag.PageSize = pageSize;

            return View(pagedTrainers);

            void KeepInputs()
            {
                ViewBag.SelectedWard = ward;
                ViewBag.SelectedDistrict = district;
                ViewBag.SelectedProvince = province;
                ViewBag.SearchTerm = searchTerm;
            }
        }



        /*— helpers ————————————————————————————————*/
        private string ExtractCityFromAddress(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                return "";

            return address
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Last()
                .Trim();
        }

        private static readonly List<string> _vnCities = new()
{
    "An Giang", "Ba Ria - Vung Tau", "Bac Giang", "Bac Kan", "Bac Lieu", "Bac Ninh", "Ben Tre", "Binh Dinh",
    "Binh Duong", "Binh Phuoc", "Binh Thuan", "Ca Mau", "Can Tho", "Cao Bang", "Da Nang", "Dak Lak",
    "Dak Nong", "Dien Bien", "Dong Nai", "Dong Thap", "Gia Lai", "Ha Giang", "Ha Nam", "Ha Noi",
    "Ha Tinh", "Hai Duong", "Hai Phong", "Hau Giang", "Hoa Binh", "Hung Yen", "Khanh Hoa", "Kien Giang",
    "Kon Tum", "Lai Chau", "Lam Dong", "Lang Son", "Lao Cai", "Long An", "Nam Dinh", "Nghe An",
    "Ninh Binh", "Ninh Thuan", "Phu Tho", "Phu Yen", "Quang Binh", "Quang Nam", "Quang Ngai",
    "Quang Ninh", "Quang Tri", "Soc Trang", "Son La", "Tay Ninh", "Thai Binh", "Thai Nguyen",
    "Thanh Hoa", "Thua Thien Hue", "Tien Giang", "TP.HCM", "Tra Vinh", "Tuyen Quang",
    "Vinh Long", "Vinh Phuc", "Yen Bai"
};

        private List<string> GetVietnamCities() => _vnCities;



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePendingSurprise(int trainerPTID)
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
                // Lấy AccountID từ session
                string accountIdStr = HttpContext.Session.GetString("AccountID");
                Console.WriteLine($"Session AccountID raw: {accountIdStr}");
                int? accountID = int.TryParse(accountIdStr, out int parsedId) ? parsedId : (int?)null;
                Console.WriteLine($"Parsed AccountID: {accountID}");

                if (!accountID.HasValue || accountID <= 0)
                {
                    TempData["Message"] = "Vui lòng đăng nhập để gửi surprise.";
                    TempData["MessageType"] = "error";
                    return RedirectToAction("Login", "Authentication");
                }

                var surpriseCreate = new GFY_GymForYou.Models.DTOs.SurpriseCreateDto
                {
                    AccountID = accountID.Value,
                    TrainerPTID = trainerPTID

                };

                // Log payload
                var payload = System.Text.Json.JsonSerializer.Serialize(surpriseCreate);
                Console.WriteLine($"Sending payload to API: {payload}");

                var content = new StringContent(payload, Encoding.UTF8, "application/json");
                var apiUrl = $"{_apiUrl}/Surprise";
                Console.WriteLine($"Calling API: {apiUrl}");

                var response = await _httpClient.PostAsync(apiUrl, content);
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"API error: Status {response.StatusCode}, Content: {errorContent}");
                    TempData["Message"] = $"Lỗi khi gửi surprise: {response.StatusCode} - {errorContent}";
                    TempData["MessageType"] = "error";
                    return RedirectToAction("IntroduceTrainer", new { id = trainerPTID });
                }

                var json = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"API response: {json}");

                var apiResponse = System.Text.Json.JsonSerializer.Deserialize<APIResponse<GFY_GymForYou.Models.DTOs.SurpriseDto>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (apiResponse?.Code != "1000")
                {
                    Console.WriteLine($"API returned non-success code: {apiResponse?.Code}");
                    TempData["Message"] = "API error: " + (apiResponse?.Result?.ToString() ?? "Unknown");
                    TempData["MessageType"] = "error";
                    return RedirectToAction("IntroduceTrainer", new { id = trainerPTID });
                }

                TempData["Message"] = "Trainer has been added to favorites";
                TempData["MessageType"] = "success";
                TempData["HasSurprise"] = "true"; // Đặt cờ để hiển thị nút Unsurprise
                return RedirectToAction("IntroduceTrainer", new { id = trainerPTID });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in CreatePendingSurprise: {ex.Message}\nStackTrace: {ex.StackTrace}");
                TempData["Message"] = "System error: " + ex.Message;
                TempData["MessageType"] = "error";
                return RedirectToAction("IntroduceTrainer", new { id = trainerPTID });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unsurprise(int trainerPTID)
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
                string accountIdStr = HttpContext.Session.GetString("AccountID");
                if (!int.TryParse(accountIdStr, out int accountID) || accountID <= 0)
                {
                    string msg = "Vui lòng đăng nhập để huỷ surprise.";
                    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                        return Json(new { success = false, message = msg });

                    TempData["Message"] = msg;
                    TempData["MessageType"] = "error";
                    return RedirectToAction("Login", "Authentication");
                }

                // Gọi API để tìm surprise
                var searchUrl = $"{_apiUrl}/Surprise/search?accountId={accountID}&trainerPTID={trainerPTID}";
                var searchResponse = await _httpClient.GetAsync(searchUrl);

                if (!searchResponse.IsSuccessStatusCode)
                {
                    string msg = "Không thể tìm surprise để xóa.";
                    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                        return Json(new { success = false, message = msg });

                    TempData["Message"] = msg;
                    TempData["MessageType"] = "error";
                    return RedirectToAction("IntroduceTrainer", new { id = trainerPTID });
                }

                var json = await searchResponse.Content.ReadAsStringAsync();
                var searchResult = System.Text.Json.JsonSerializer.Deserialize<APIResponse<List<GFY_GymForYou.Models.DTOs.SurpriseDto>>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                var surpriseToDelete = searchResult?.Result?.FirstOrDefault();
                if (surpriseToDelete == null)
                {
                    string msg = "Không tìm thấy surprise phù hợp để xóa.";
                    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                        return Json(new { success = false, message = msg });

                    TempData["Message"] = msg;
                    TempData["MessageType"] = "error";
                    return RedirectToAction("IntroduceTrainer", new { id = trainerPTID });
                }

                // DELETE
                var deleteResponse = await _httpClient.DeleteAsync($"{_apiUrl}/Surprise/{surpriseToDelete.ID}");
                if (!deleteResponse.IsSuccessStatusCode)
                {
                    string msg = "Xóa surprise thất bại.";
                    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                        return Json(new { success = false, message = msg });

                    TempData["Message"] = msg;
                    TempData["MessageType"] = "error";
                    return RedirectToAction("IntroduceTrainer", new { id = trainerPTID });
                }

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return Json(new { success = true });


                TempData["Message"] = "Trainer has been removed from favorites.";
                TempData["MessageType"] = "success";
                TempData["HasSurprise"] = "false";
                return RedirectToAction("IntroduceTrainer", new { id = trainerPTID });
            }
            catch (Exception ex)
            {
                string msg = "Lỗi hệ thống: " + ex.Message;
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return Json(new { success = false, message = msg });

                TempData["Message"] = msg;
                TempData["MessageType"] = "error";
                return RedirectToAction("IntroduceTrainer", new { id = trainerPTID });
            }
        }


        public async Task<IActionResult> SubscribedTrainers([FromQuery] int page = 1)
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
                // Get AccountID from session
                var accountIdStr = HttpContext.Session.GetString("AccountID");
                if (string.IsNullOrEmpty(accountIdStr) || !int.TryParse(accountIdStr, out int accountId) || accountId <= 0)
                {
                    ViewBag.Message = "Vui lòng đăng nhập để xem huấn luyện viên đã đăng ký.";
                    ViewBag.MessageType = "error";
                    return View("SubscribedTrainers", new List<TrainerDTO>());
                }

                // Call the API to get subscribed trainers
                var response = await _httpClient.GetAsync($"{_apiUrl}/Surprise/subscribed/{accountId}");
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Lỗi khi lấy danh sách huấn luyện viên đã đăng ký.";
                    ViewBag.MessageType = "error";
                    return View("SubscribedTrainers", new List<TrainerDTO>());
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = System.Text.Json.JsonSerializer.Deserialize<APIResponse<List<TrainerDTO>>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiResponse?.Code != "1000" || apiResponse.Result == null)
                {
                    ViewBag.Message = $"Lỗi API: {(apiResponse?.Result?.ToString() ?? "Không xác định")}";
                    ViewBag.MessageType = "error";
                    return View("SubscribedTrainers", new List<TrainerDTO>());
                }

                var trainers = apiResponse.Result;

                // Adjust image URLs and fetch Surprise status
                foreach (var trainer in trainers)
                {
                    if (!string.IsNullOrEmpty(trainer.AvatarUrl) && !trainer.AvatarUrl.StartsWith("http"))
                    {
                        trainer.AvatarUrl = $"http://localhost:5002/{trainer.AvatarUrl.TrimStart('/')}";
                    }

                    

                    // Fetch Surprise status
                    var surpriseResponse = await _httpClient.GetAsync($"{_apiUrl}/Surprise/search?accountId={accountId}&trainerPTID={trainer.ID}");
                    if (surpriseResponse.IsSuccessStatusCode)
                    {
                        var surpriseJson = await surpriseResponse.Content.ReadAsStringAsync();
                        var surpriseApi = System.Text.Json.JsonSerializer.Deserialize<APIResponse<List<SurpriseDto>>>(surpriseJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                        var surprise = surpriseApi?.Result?.FirstOrDefault();
                        trainer.SurpriseStatus = surprise?.Status; // "Pending", "Liked", or null
                    }
                    else
                    {
                        trainer.SurpriseStatus = null;
                    }
                }

                // Pagination logic
                const int pageSize = 8;
                int totalItems = trainers.Count;
                int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
                page = Math.Max(1, page);
                page = Math.Min(page, totalPages > 0 ? totalPages : 1);

                var paginatedTrainers = trainers
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                // Get cart count
                ViewBag.AccountId = accountIdStr; // Keep as string for consistency
                ViewBag.CartCount = 0;
                try
                {
                    var cartRes = await _httpClient.GetAsync($"{_apiUrl}/Cart/GetCartCount/{accountId}");
                    if (cartRes.IsSuccessStatusCode)
                    {
                        var cartJson = await cartRes.Content.ReadAsStringAsync();
                        var cartApi = System.Text.Json.JsonSerializer.Deserialize<APIResponse<int>>(cartJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (cartApi?.Code == "1000")
                        {
                            ViewBag.CartCount = cartApi.Result;
                        }
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.Message = "Lỗi khi lấy số lượng giỏ hàng.";
                    ViewBag.MessageType = "error";
                }

                // Pass pagination info to the view
                ViewBag.CurrentPage = page;
                ViewBag.TotalPages = totalPages;
                ViewBag.TotalItems = totalItems;
                ViewBag.PageSize = pageSize;

                return View("SubscribedTrainers", paginatedTrainers);
            }
            catch (Exception ex)
            {
                
                ViewBag.Message = "Lỗi hệ thống: " + ex.Message;
                ViewBag.MessageType = "error";
                return View("SubscribedTrainers", new List<TrainerDTO>());
            }
        }

        
    }
}