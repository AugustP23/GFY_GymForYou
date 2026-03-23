using GFY_GymForYou.HttpResponse;
using GFY_GymForYou.Models.DTOs;
using GFY_GymForYou.Models.ViewModels;
using GFY_GymForYou.UtilityTools;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace GFY_GymForYou.Controllers
{
    public class ProfileController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly IWebHostEnvironment _environment;
        private readonly string _apiUrl = "http://localhost:5214/apigateway";

        public ProfileController(HttpClient httpClient, IWebHostEnvironment environment)
        {
            _httpClient = httpClient;
            _environment = environment;
        }

        public async Task<IActionResult> Details()
        {
            var userJson = HttpContext.Session.GetString("UserInfo");
            if (string.IsNullOrEmpty(userJson))
                return RedirectToAction("Login", "Profile");

            var user = JsonSerializer.Deserialize<AccountDTO>(userJson);
            if (user == null)
                return RedirectToAction("Login", "Profile");

            var response = await _httpClient.GetAsync($"{_apiUrl}/Account/GetAccountByMail/{user.Mail}");
            if (!response.IsSuccessStatusCode)
                return View(null);

            var responseContent = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<APIResponse<AccountDTO>>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            var updatedUser = apiResponse?.Result;
            if (updatedUser == null)
                return View(null);

            ViewBag.RoleID = HttpContext.Session.GetString("RoleID");

            // Check TrainerHistory for the account
            bool hasTrainerHistory = false;
            var historyResponse = await _httpClient.GetAsync($"{_apiUrl}/TrainerHistory/byAccount/{updatedUser.Id}");
            if (historyResponse.IsSuccessStatusCode)
            {
                var historyContent = await historyResponse.Content.ReadAsStringAsync();
                var historyApiResponse = JsonSerializer.Deserialize<APIResponse<IEnumerable<TrainerHistoryDTO>>>(historyContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (historyApiResponse?.Code == "1000" && historyApiResponse.Result?.Any() == true)
                {
                    hasTrainerHistory = true;
                }
            }

            ViewBag.HasTrainerHistory = hasTrainerHistory;

            // Get Trainer information (if any)
            TrainerDTO trainer = null;
            var trainerResponse = await _httpClient.GetAsync($"{_apiUrl}/Trainers/byAccount/{updatedUser.Id}");
            if (trainerResponse.IsSuccessStatusCode)
            {
                var trainerContent = await trainerResponse.Content.ReadAsStringAsync();
                var trainerApiResponse = JsonSerializer.Deserialize<APIResponse<TrainerDTO>>(trainerContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                trainer = trainerApiResponse?.Result;
            }

            ViewBag.HasTrainer = trainer != null;
            ViewBag.TrainerId = trainer?.ID; // Pass TrainerId to ViewBag for Edit Trainer link
            ViewBag.TrainerStatus = trainer?.Status;
            return View(updatedUser);
        }



        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            var userJson = HttpContext.Session.GetString("UserInfo");
            if (string.IsNullOrEmpty(userJson))
                return RedirectToAction("Login", "Profile");

            var user = JsonSerializer.Deserialize<AccountCUDTO>(userJson);
            if (user == null) return RedirectToAction("Login", "Profile");

            var response = await _httpClient.GetAsync($"{_apiUrl}/Account/GetAccountByMail/{user.Mail}");
            if (!response.IsSuccessStatusCode)
                return View(null);

            var responseContent = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<APIResponse<AccountCUDTO>>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return View(apiResponse?.Result);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(AccountCUDTO model)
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
                return View(model);

            if (!string.IsNullOrWhiteSpace(model.Password))
                model.Password = HashTool.Md5Hash(model.Password);
            else
                model.Password = "";

            // Xử lý ảnh upload
            if (model.ImgFile == null || model.ImgFile.Length == 0)
            {
                
                var user = string.IsNullOrEmpty(userJson)
                    ? null
                    : JsonSerializer.Deserialize<AccountCUDTO>(userJson);

                if (user != null)
                {
                    model.Img = user.Img;
                }
            }
            else
            {

                var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsPath))
                    Directory.CreateDirectory(uploadsPath);

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(model.ImgFile.FileName);
                var filePath = Path.Combine(uploadsPath, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ImgFile.CopyToAsync(stream);
                }

                model.Img = uniqueFileName;
            }

            var response = await _httpClient.PutAsJsonAsync($"{_apiUrl}/Account/EditPersonalUser", model);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine("🛑 API error: " + errorContent);
                ModelState.AddModelError("", $"Update failed: {errorContent}");
                return View(model);
            }

            var refetchResponse = await _httpClient.GetAsync($"{_apiUrl}/Account/GetAccountByMail/{model.Mail}");
            if (refetchResponse.IsSuccessStatusCode)
            {
                var content = await refetchResponse.Content.ReadAsStringAsync();
                var apiRefetch = JsonSerializer.Deserialize<APIResponse<AccountCUDTO>>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (apiRefetch?.Result != null)
                {
                    HttpContext.Session.SetString("UserInfo", JsonSerializer.Serialize(apiRefetch.Result));
                }
            }

            TempData["Success"] = "Update successful!";
            return RedirectToAction("Details");
        }


        [HttpGet]
        public async Task<IActionResult> ChangePassword()
        {
            var userJson = HttpContext.Session.GetString("UserInfo");
            if (string.IsNullOrEmpty(userJson))
                return RedirectToAction("Login");

            ViewBag.RoleID = HttpContext.Session.GetString("RoleID");

            var user = JsonSerializer.Deserialize<AccountDTO>(userJson);

            // Nếu role là Trainer (3) thì lấy TrainerId
            if (ViewBag.RoleID == "3")
            {
                var trainerResponse = await _httpClient.GetAsync($"{_apiUrl}/Trainers/byAccount/{user.Id}");
                if (trainerResponse.IsSuccessStatusCode)
                {
                    var trainerContent = await trainerResponse.Content.ReadAsStringAsync();
                    var trainerApiResponse = JsonSerializer.Deserialize<APIResponse<TrainerDTO>>(trainerContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    ViewBag.TrainerId = trainerApiResponse?.Result?.ID;
                }
            }

            return View(new ChangePasswordViewModel { Id = user.Id });
        }


        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
                return RedirectToAction("Login", "Authentication");

            var user = JsonSerializer.Deserialize<AccountDTO>(userJson);
            ViewBag.RoleID = HttpContext.Session.GetString("RoleID");

            if (ViewBag.RoleID == "3")
            {
                var trainerResponse = await _httpClient.GetAsync($"{_apiUrl}/Trainers/byAccount/{user.Id}");
                if (trainerResponse.IsSuccessStatusCode)
                {
                    var trainerContent = await trainerResponse.Content.ReadAsStringAsync();
                    var trainerApiResponse = JsonSerializer.Deserialize<APIResponse<TrainerDTO>>(trainerContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    ViewBag.TrainerId = trainerApiResponse?.Result?.ID;
                }
            }

            if (!ModelState.IsValid)
                return View(model);

            // Lấy thông tin người dùng
            var response = await _httpClient.GetAsync($"{_apiUrl}/Account/GetAccountById/{model.Id}");
            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Can't get the User's Account.");
                return View(model);
            }

            var content = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<APIResponse<AccountDTO>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            var account = apiResponse?.Result;

            if (account == null)
            {
                ModelState.AddModelError("", "Account not Exist.");
                return View(model);
            }

            var currentHashed = HashTool.Md5Hash(model.CurrentPassword);
            if (currentHashed != account.Password)
            {
                ModelState.AddModelError("CurrentPassword", "Current password not correct.");
                return View(model);
            }

            var formData = new MultipartFormDataContent();
            formData.Add(new StringContent(model.Id.ToString()), "id");
            formData.Add(new StringContent(model.NewPassword), "password");

            var updateResponse = await _httpClient.PutAsync($"{_apiUrl}/Account/EditPassword", formData);

            if (!updateResponse.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Failed to change password.");
                return View(model);
            }

            TempData["Success"] = "Password was updated.";
            return RedirectToAction("ChangePassword");
        }


        //quan
        [HttpGet]
        [Route("Details/{id}")]
        public async Task<IActionResult> TrainerProfile(int id)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");
           
            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            //var role = HttpContext.Session.GetString("RoleID");
            //if (role != "3")
            //{
            //    return View("~/Views/Error/ErrorPage.cshtml");
            //}
            ViewBag.RoleID = HttpContext.Session.GetString("RoleID");
            try
            {
                var response = await _httpClient.GetAsync($"{_apiUrl}/Trainers/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Trainer not found.";
                    ViewBag.MessageType = "error";
                    return View(new TrainerDTO());
                }



                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<TrainerDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiResponse?.Code != "1000")
                {
                    ViewBag.Message = "API error: " + (apiResponse?.Result?.ToString() ?? "Unknown");
                    ViewBag.MessageType = "error";
                    return View(new TrainerDTO());
                }

                var trainer = apiResponse.Result;

                if (!string.IsNullOrEmpty(trainer.AvatarUrl) && !trainer.AvatarUrl.StartsWith("http"))
                {
                    trainer.AvatarUrl = $"http://localhost:5002/{trainer.AvatarUrl.TrimStart('/')}";
                }
                // ✅ Thêm logic kiểm tra TrainerHistory
                bool hasTrainerHistory = false;
                var historyResponse = await _httpClient.GetAsync($"{_apiUrl}/TrainerHistory/byAccount/{trainer.AccountID}");
                if (historyResponse.IsSuccessStatusCode)
                {
                    var historyContent = await historyResponse.Content.ReadAsStringAsync();
                    var historyApiResponse = JsonSerializer.Deserialize<APIResponse<IEnumerable<TrainerHistoryDTO>>>(historyContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (historyApiResponse?.Code == "1000" && historyApiResponse.Result?.Any() == true)
                    {
                        hasTrainerHistory = true;
                    }
                }

                // Get Trainer information (if any)
                TrainerDTO trainer1 = null;
                var trainerResponse = await _httpClient.GetAsync($"{_apiUrl}/Trainers/byAccount/{trainer.ID}");
                if (trainerResponse.IsSuccessStatusCode)
                {
                    var trainerContent = await trainerResponse.Content.ReadAsStringAsync();
                    var trainerApiResponse = JsonSerializer.Deserialize<APIResponse<TrainerDTO>>(trainerContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    trainer1 = trainerApiResponse?.Result;
                }
                ViewBag.TrainerId = trainer?.ID;

                ViewBag.HasTrainerHistory = hasTrainerHistory;
                return View("TrainerProfile", trainer);
            }
            catch (Exception ex)
            {
                ViewBag.Message = "System error: " + ex.Message;
                ViewBag.MessageType = "error";
                return View(new TrainerDTO());
            }
        }
    }
}
