
using GFY_GymForYou.Models.DTOs;
using GFY_GymForYou.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using static GFY_GymForYou.Models.DTOs.PaymentDTO;

namespace GFY_GymForYou.Controllers
{
    public class HomeController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly IWebHostEnvironment _environment;
        private readonly string _apiUrl = "http://localhost:5214/apigateway";

        public HomeController(HttpClient httpClient, IWebHostEnvironment environment)
        {
            _httpClient = httpClient;
            _environment = environment;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            var viewModel = new HomeViewModel
            {
                Products = new List<ShopDTO>(),
                Exercises = new List<ExerciseDTO>(),
                ExerciseGroups = new List<ExerciseGroupDTO>()
            };

            
            string accountId = HttpContext.Session.GetString("AccountID") ?? "0";

            if (string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }

                if (!string.IsNullOrEmpty(userJson))
            {
                ViewBag.AccountId = accountId;
                ViewBag.CartCount = 0;

                // Deserialize Account và kiểm tra missing fields
                try
                {
                    viewModel.Account = JsonSerializer.Deserialize<AccountCUDTO>(userJson, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    var missingFields = new List<string>();
                    if (string.IsNullOrWhiteSpace(viewModel.Account.Phone) || viewModel.Account.Phone == "0000000000")
                        missingFields.Add("Phone Number");
                    if (string.IsNullOrWhiteSpace(viewModel.Account.Cccd) || viewModel.Account.Cccd == "000000000000")
                        missingFields.Add("Citizen ID");
                    if (string.IsNullOrWhiteSpace(viewModel.Account.Address) || viewModel.Account.Address == "None")
                        missingFields.Add("Address");
                    if (string.IsNullOrWhiteSpace(viewModel.Account.Img) || viewModel.Account.Img == "None" || viewModel.Account.Img == "")
                        missingFields.Add("Profile Picture");

                    if (missingFields.Any())
                    {
                        viewModel.GeneralWarningMessage = "Missing Information: " + string.Join(", ", missingFields) + ". Please update your profile.";
                    }
                }
                catch (JsonException)
                {
                    viewModel.GeneralWarningMessage = "Failed to load user information: Invalid session data.";
                }

				try
				{
					var subscriptionResponse = await _httpClient.GetAsync($"{_apiUrl}/Payments/GetByAccountId?accountId={accountId}");
					if (subscriptionResponse.IsSuccessStatusCode)
					{
						var subscriptionJson = await subscriptionResponse.Content.ReadAsStringAsync();
						var subscriptionApiResponse = JsonSerializer.Deserialize<APIResponse<List<AccountVipSubscriptionDTO>>>(subscriptionJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

						if (subscriptionApiResponse?.Code == "1000" && subscriptionApiResponse.Result != null)
						{
							var currentDate = DateTime.Now; // 09:46 PM +07, Thursday, June 26, 2025
							foreach (var subscription in subscriptionApiResponse.Result)
							{
								Console.WriteLine($"Checking subscription ID: {subscription.ID}, Status: {subscription.Status}, EndDate: {subscription.EndDate}");
								if (subscription.Status == "Active" && subscription.EndDate.HasValue && subscription.EndDate < currentDate)
								{
									var updateRequest = new
									{
										id = subscription.ID,
										status = "Inactive"
									};
									Console.WriteLine($"Sending update request to /Payments/UpdatePaymentStatus/{subscription.ID}: {JsonSerializer.Serialize(updateRequest)}");
									var updateResponse = await _httpClient.PutAsJsonAsync($"{_apiUrl}/Payments/UpdatePaymentStatus/{subscription.ID}", updateRequest);
									if (updateResponse.IsSuccessStatusCode)
									{
										Console.WriteLine($"Successfully updated subscription {subscription.ID} to Inactive.");
									}
									else
									{
										var errorContent = await updateResponse.Content.ReadAsStringAsync();
										Console.WriteLine($"Failed to update subscription {subscription.ID}. Status: {updateResponse.StatusCode}, Details: {errorContent}");
									}
								}
							}
						}
					}
				}
				catch (Exception ex)
				{
					Console.WriteLine("Lỗi khi kiểm tra/cập nhật gói VIP: " + ex.Message);
				}
			}
            else
            {
                viewModel.GeneralWarningMessage = "Please log in to view personalized content.";
            }

            // Tạo các task gọi API song song
            var tasks = new List<Task>();

            Task getCartCountTask = Task.CompletedTask;
            Task<bool> getTrainerHistoryTask = Task.FromResult(false);
            Task getProductsTask = Task.CompletedTask;
            Task getExercisesTask = Task.CompletedTask;
            Task getExerciseGroupsTask = Task.CompletedTask;

            if (!string.IsNullOrEmpty(userJson))
            {
                getCartCountTask = GetCartCountAsync(accountId);
                getTrainerHistoryTask = GetTrainerHistoryAsync(accountId);
            }

            getProductsTask = GetProductsAsync();
            getExercisesTask = GetExercisesAsync();
            getExerciseGroupsTask = GetExerciseGroupsAsync();

            tasks.Add(getCartCountTask);
            tasks.Add(getTrainerHistoryTask);
            tasks.Add(getProductsTask);
            tasks.Add(getExercisesTask);
            tasks.Add(getExerciseGroupsTask);

            await Task.WhenAll(tasks);

            // Lấy kết quả các task
            if (!string.IsNullOrEmpty(userJson))
            {
                ViewBag.CartCount = ((Task<int>)getCartCountTask).Result;

                bool hasTrainerHistory = ((Task<bool>)getTrainerHistoryTask).Result;
                ViewBag.HasTrainerHistory = hasTrainerHistory;

                if (hasTrainerHistory)
                {
                    viewModel.TrainerWarningMessage = "Your trainer information is being updated. Please wait up to 48 hours.";
                }
            }

            viewModel.Products = ((Task<List<ShopDTO>>)getProductsTask).Result ?? new List<ShopDTO>();
            viewModel.Exercises = ((Task<List<ExerciseDTO>>)getExercisesTask).Result ?? new List<ExerciseDTO>();
            viewModel.ExerciseGroups = ((Task<List<ExerciseGroupDTO>>)getExerciseGroupsTask).Result ?? new List<ExerciseGroupDTO>();

            return View("~/Views/Home/Index.cshtml", viewModel);
        }

        // Helper methods

        private async Task<int> GetCartCountAsync(string accountId)
        {
            try
            {
                var cartRes = await _httpClient.GetAsync($"{_apiUrl}/Cart/GetCartCount/{accountId}");
                if (cartRes.IsSuccessStatusCode)
                {
                    var cartJson = await cartRes.Content.ReadAsStringAsync();
                    var cartApi = JsonSerializer.Deserialize<APIResponse<int>>(cartJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (cartApi?.Code == "1000")
                    {
                        return cartApi.Result;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi lấy giỏ hàng: " + ex.Message);
            }
            return 0;
        }

        private async Task<bool> GetTrainerHistoryAsync(string accountId)
        {
            try
            {
                var historyResponse = await _httpClient.GetAsync($"{_apiUrl}/TrainerHistory/byAccount/{accountId}");
                if (historyResponse.IsSuccessStatusCode)
                {
                    var historyContent = await historyResponse.Content.ReadAsStringAsync();
                    var historyApiResponse = JsonSerializer.Deserialize<APIResponse<IEnumerable<TrainerHistoryDTO>>>(historyContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (historyApiResponse?.Code == "1000" && historyApiResponse.Result?.Any() == true)
                    {
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi lấy TrainerHistory: " + ex.Message);
            }
            return false;
        }

        private async Task<List<ShopDTO>> GetProductsAsync()
        {
            try
            {
                var shopResponse = await _httpClient.GetAsync($"{_apiUrl}/Shops/GetAll");
                if (shopResponse.IsSuccessStatusCode)
                {
                    var shopJson = await shopResponse.Content.ReadAsStringAsync();
                    var shopApiResponse = JsonSerializer.Deserialize<APIResponse<List<ShopDTO>>>(shopJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (shopApiResponse?.Code == "1000" && shopApiResponse.Result != null)
                    {
                        return shopApiResponse.Result
                            .Where(p => p.Status == "Active")
                            .OrderByDescending(p => p.Id)
                            .Take(4)
                            .ToList();
                    }
                }
            }
            catch { }
            return new List<ShopDTO>();
        }

        private async Task<List<ExerciseDTO>> GetExercisesAsync()
        {
            try
            {
                var exerciseResponse = await _httpClient.GetAsync($"{_apiUrl}/Exercises");
                if (exerciseResponse.IsSuccessStatusCode)
                {
                    var exerciseJson = await exerciseResponse.Content.ReadAsStringAsync();
                    var exerciseApiResponse = JsonSerializer.Deserialize<APIResponse<List<ExerciseDTO>>>(exerciseJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (exerciseApiResponse?.Code == "1000" && exerciseApiResponse.Result != null)
                    {
                        return exerciseApiResponse.Result
                            .Where(e => e.Status == "Active")
                            .OrderBy(e => e.ID)
                            .Take(7)
                            .ToList();
                    }
                }
            }
            catch { }
            return new List<ExerciseDTO>();
        }

        private async Task<List<ExerciseGroupDTO>> GetExerciseGroupsAsync()
        {
            try
            {
                var groupResponse = await _httpClient.GetAsync($"{_apiUrl}/ExerciseGroups");
                if (groupResponse.IsSuccessStatusCode)
                {
                    var groupJson = await groupResponse.Content.ReadAsStringAsync();
                    var groupApiResponse = JsonSerializer.Deserialize<APIResponse<List<ExerciseGroupDTO>>>(groupJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (groupApiResponse?.Code == "1000" && groupApiResponse.Result != null)
                    {
                        return groupApiResponse.Result
                            .Where(g => g.Status == true)
                            .Take(7)
                            .ToList();
                    }
                }
            }
            catch { }
            return new List<ExerciseGroupDTO>();
        }



        public async Task<IActionResult> Report()
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";
            var token = HttpContext.Session.GetString("JWTToken");

            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Authentication");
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
            //--------------------------

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Report([FromForm] ReportCUDTO reportCreate, IFormFile? ImageFile)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            if (ImageFile != null && ImageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads/reports");
                Directory.CreateDirectory(uploadsFolder);

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(ImageFile.FileName)}";
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }

                reportCreate.ImageUrl = $"/uploads/reports/{fileName}";
            }

            // Gửi lên API Gateway
            var response = await _httpClient.PostAsJsonAsync($"{_apiUrl}/Report/Add", reportCreate);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Message = "❌ Failed to send report.";
                ViewBag.MessageType = "error";
                return View("~/Views/Home/Report.cshtml");
            }

            var apiResponse = await response.Content.ReadFromJsonAsync<APIResponse<ReportCUDTO>>();

            if (apiResponse?.Code == "1000") // Thành công (code = 0)
            {
                ViewBag.Message = "✅ Report submitted successfully.";
                ViewBag.MessageType = "success";
            }
            else
            {
                ViewBag.Message = $"❌ Failed to submit report. Code: {apiResponse?.Code}";
                ViewBag.MessageType = "error";
            }

            return View("~/Views/Home/Report.cshtml");
        }

        public IActionResult PricingVip()
        {

            return View("~/Views/Home/PricingVip.cshtml");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult AboutUs()
        {
            return View("~/Views/Home/AboutUs.cshtml");
        }
    }
}