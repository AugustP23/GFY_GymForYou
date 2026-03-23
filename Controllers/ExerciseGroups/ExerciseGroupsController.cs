using GFY_GymForYou.Models.ViewModels;
using System.Text.Json;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using GFY_GymForYou.Models.DTOs;
using GFY_GymForYou.Models;

namespace GFY_GymForYou.Controllers
{
    public class ExerciseGroupsController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl;

        public ExerciseGroupsController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClient = httpClientFactory.CreateClient();
            _apiUrl = configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5214/apigateway";
        }

        // GET: /ExerciseGroups
        public async Task<IActionResult> Index(int page = 1)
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
                    return View("~/Views/ExerciseGroups/Index.cshtml", new ExerciseGroupIndexViewModel());
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<List<ExerciseGroupViewModel>>>(
                    json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiResponse?.Code != "1000" || apiResponse.Result == null)
                {
                    ViewBag.Message = "Không tìm thấy nhóm bài tập.";
                    ViewBag.MessageType = "error";
                    return View("~/Views/ExerciseGroups/Index.cshtml", new ExerciseGroupIndexViewModel());
                }

                var allGroups = apiResponse.Result;
                var yogaGroups = allGroups.Where(g => g.CategoryID == 3).ToList();
                var normalGroups = allGroups.Where(g => g.CategoryID != 3).ToList();


                // Phân trang cho normalGroups
                int itemsPerPage = 5;
                int totalItems = normalGroups.Count;
                int totalPages = (int)Math.Ceiling((double)totalItems / itemsPerPage);

                page = Math.Max(1, Math.Min(page, totalPages));

                var pagedNormalGroups = normalGroups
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


                // Truyền vào ViewModel
                var viewModel = new ExerciseGroupIndexViewModel
                {
                    NormalGroups = pagedNormalGroups,
                    YogaGroups = yogaGroups
                };

                // ViewBag cho phân trang
                ViewBag.CurrentPage = page;
                ViewBag.TotalPages = totalPages;

                return View("~/Views/ExerciseGroups/Index.cshtml", viewModel);
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Lỗi hệ thống: " + ex.Message;
                ViewBag.MessageType = "error";
                return View("~/Views/ExerciseGroups/Index.cshtml", new ExerciseGroupIndexViewModel());
            }
        }



        // GET: /ExerciseGroups/ExerciseDetails/{exerciseId}
   
		public async Task<IActionResult> Details(int id, int page = 1)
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
				var accountId = HttpContext.Session.GetString("AccountID");
				if (string.IsNullOrEmpty(accountId))
				{
					ViewBag.Message = "Vui lòng đăng nhập để xem chi tiết.";
					ViewBag.MessageType = "error";
					return RedirectToAction("Index");
				}

				int accountIdInt = int.Parse(accountId);

				// Check AccountVipSubscription using the correct endpoint
				var subscriptionResponse = await _httpClient.GetAsync($"{_apiUrl}/Payments/GetByAccountId?accountId={accountIdInt}");
				if (!subscriptionResponse.IsSuccessStatusCode)
				{
					ViewBag.Message = "Lỗi khi kiểm tra gói VIP.";
					ViewBag.MessageType = "error";
					return RedirectToAction("Index");
				}

				var subscriptionJson = await subscriptionResponse.Content.ReadAsStringAsync();
				var subscriptionApiResponse = JsonSerializer.Deserialize<APIResponse<List<AccountVipSubscription>>>(subscriptionJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

				if (subscriptionApiResponse?.Code != "1000" || subscriptionApiResponse.Result == null || !subscriptionApiResponse.Result.Any(s => s.Status == "Active"))
				{
					TempData["PopupMessage"] = "You do not have an active VIP package. Please register for a VIP package.";
					return RedirectToAction("Index", "VipPackage");
				}

				var response = await _httpClient.GetAsync($"{_apiUrl}/ExerciseGroups/{id}/exercises");
				var exercises = new List<ExerciseGroupExercisesViewModel>();
				if (response.IsSuccessStatusCode)
				{
					var json = await response.Content.ReadAsStringAsync();
					var apiResponse = JsonSerializer.Deserialize<APIResponse<List<ExerciseGroupExercisesViewModel>>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
					if (apiResponse?.Code == "1000" && apiResponse.Result != null)
					{
						exercises = apiResponse.Result;
						var accountExerciseId = HttpContext.Session.GetInt32("AccountExerciseId") ?? 0;
						if (accountExerciseId > 0)
						{
							foreach (var exercise in exercises)
							{
								var statusResponse = await CheckExerciseStatus(accountExerciseId, exercise.ExerciseID);
								exercise.Status = statusResponse.Result;
							}
						}
						else
						{
							foreach (var exercise in exercises)
							{
								exercise.Status = "NotStarted";
							}
						}
					}
					else
					{
						ViewBag.Message = $"Không tìm thấy bài tập cho nhóm này. API Code: {apiResponse?.Code}";
						ViewBag.MessageType = "error";
					}
				}
				else
				{
					var errorContent = await response.Content.ReadAsStringAsync();
					ViewBag.Message = $"Lỗi khi lấy danh sách bài tập: {response.StatusCode}. Chi tiết: {errorContent}";
					ViewBag.MessageType = "error";
				}

				// Pagination
				int itemsPerPage = 5;
				int totalItems = exercises.Count;
				int totalPages = (int)Math.Ceiling((double)totalItems / itemsPerPage);

				// Ensure page is valid
				page = Math.Max(1, Math.Min(page, totalPages));

				var pagedExercises = exercises
					.Skip((page - 1) * itemsPerPage)
					.Take(itemsPerPage)
					.ToList();




				// Pass pagination info
				ViewBag.CurrentPage = page;
				ViewBag.TotalPages = totalPages;

				var groupResponse = await _httpClient.GetAsync($"{_apiUrl}/ExerciseGroups/{id}");
				ExerciseGroupViewModel group = null;
				if (groupResponse.IsSuccessStatusCode)
				{
					var groupJson = await groupResponse.Content.ReadAsStringAsync();
					var groupApiResponse = JsonSerializer.Deserialize<APIResponse<ExerciseGroupViewModel>>(groupJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
					if (groupApiResponse?.Code == "1000" && groupApiResponse.Result != null)
					{
						group = groupApiResponse.Result;
					}
				}

				if (group == null)
				{
					ViewBag.Message = (ViewBag.Message ?? "") + " Không thể lấy thông tin nhóm bài tập.";
					ViewBag.MessageType = "error";
					ViewBag.ExerciseGroup = new ExerciseGroupViewModel { Name = "Không xác định" };
				}
				else
				{
					ViewBag.ExerciseGroup = group;
				}
                //them cart count
                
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

                return View("~/Views/ExerciseGroups/Details.cshtml", pagedExercises);
			}
			catch (Exception ex)
			{
				ViewBag.Message = "Lỗi hệ thống: " + ex.Message;
				ViewBag.MessageType = "error";
				ViewBag.ExerciseGroup = new ExerciseGroupViewModel { Name = "Không xác định" };
				return View("~/Views/ExerciseGroups/Details.cshtml", new List<ExerciseGroupExercisesViewModel>());
			}
		}

		// GET: /ExerciseGroups/ExerciseDetails/{exerciseId}
		    [HttpGet]
        public async Task<IActionResult> ExerciseDetails(int exerciseId)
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
                var groupId = HttpContext.Session.GetInt32("SelectedGroupId") ?? 0;
                ViewBag.GroupId = groupId;

                var accountExerciseId = HttpContext.Session.GetInt32("AccountExerciseId") ?? 0;

                // Lưu ExerciseId vào session
                HttpContext.Session.SetInt32("ExerciseId", exerciseId);

                // Gọi API Exercises/{id}
                var exerciseResponse = await _httpClient.GetAsync($"{_apiUrl}/Exercises/{exerciseId}");
                if (!exerciseResponse.IsSuccessStatusCode)
                {
                    ViewBag.Message = $"Lỗi khi lấy thông tin bài tập: {exerciseResponse.ReasonPhrase}";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(Index));
                }

                var exerciseJson = await exerciseResponse.Content.ReadAsStringAsync();
                var exerciseApiResponse = JsonSerializer.Deserialize<APIResponse<ExerciseDTO>>(exerciseJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (exerciseApiResponse?.Code != "1000" || exerciseApiResponse.Result == null)
                {
                    ViewBag.Message = "Không tìm thấy thông tin bài tập.";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(Index));
                }

                var exercise = exerciseApiResponse.Result;

                // Lấy ImgList và Steps từ ExerciseDetails trong exercise
                var steps = exercise.ExerciseDetails?.Select(d => d.Description).ToList() ?? new List<string>();
                var imgList = exercise.ExerciseDetails?
                                    .Select(d => d.img)
                                    .Where(img => !string.IsNullOrEmpty(img))
                                    .ToList() ?? new List<string>();

                var combinedModel = new ExerciseDetailVideoDTO
                {
                    Video = exercise.Video ?? string.Empty,
                    Steps = steps,
                    ImgList = imgList,
                    Id = exercise.ID,
                    CategoryID = exercise.CategoryID
                };

                ViewBag.Exercise = exercise;

                // Lấy danh sách các bài tập trong nhóm nếu có
                var exercises = new List<ExerciseGroupExercisesViewModel>();
                if (groupId > 0)
                {
                    var exercisesResponse = await _httpClient.GetAsync($"{_apiUrl}/ExerciseGroups/{groupId}/exercises");
                    if (exercisesResponse.IsSuccessStatusCode)
                    {
                        var exercisesJson = await exercisesResponse.Content.ReadAsStringAsync();
                        var exercisesApiResponse = JsonSerializer.Deserialize<APIResponse<List<ExerciseGroupExercisesViewModel>>>(exercisesJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                        if (exercisesApiResponse?.Code == "1000" && exercisesApiResponse.Result != null)
                        {
                            exercises = exercisesApiResponse.Result;

                            foreach (var ex in exercises)
                            {
                                var exerciseStatusResponse = await CheckExerciseStatus(accountExerciseId, ex.ExerciseID);
                                ex.Status = exerciseStatusResponse.Result;
                            }
                        }
                        else
                        {
                            ViewBag.Message = $"Không tìm thấy bài tập cho nhóm này. API Code: {exercisesApiResponse?.Code}";
                            ViewBag.MessageType = "error";
                        }
                    }
                    else
                    {
                        ViewBag.Message = $"Lỗi khi lấy danh sách bài tập: {exercisesResponse.StatusCode}";
                        ViewBag.MessageType = "error";
                    }
                }

                ViewBag.ExercisesList = exercises;

                var currentStatusResponse = await CheckExerciseStatus(accountExerciseId, exerciseId);
                ViewBag.Status = currentStatusResponse.Result;
                ViewBag.StatusCode = currentStatusResponse.Code;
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
                return View("~/Views/ExerciseGroups/ExerciseDetails.cshtml", combinedModel);
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Lỗi hệ thống: " + ex.Message;
                ViewBag.MessageType = "error";
                return RedirectToAction(nameof(Index));
            }
        }



        private int GetCurrentAccountId()
        {
            var accountId = HttpContext.Session.GetString("AccountID");
            if (string.IsNullOrEmpty(accountId))
            {
                throw new UnauthorizedAccessException("Người dùng chưa đăng nhập.");
            }
            return int.Parse(accountId);
        }

        [HttpPost]
        public async Task<IActionResult> SelectGroup(int groupId)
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
                var accountId = GetCurrentAccountId();

                var checkResponse = await _httpClient.GetAsync($"{_apiUrl}/AccountExercises?accountId={accountId}&groupId={groupId}");
                if (checkResponse.IsSuccessStatusCode)
                {
                    var checkJson = await checkResponse.Content.ReadAsStringAsync();
                    var checkApiResponse = JsonSerializer.Deserialize<APIResponse<AccountExerciseDTO>>(checkJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (checkApiResponse?.Code == "1000" && checkApiResponse.Result != null)
                    {
                        HttpContext.Session.SetInt32("AccountExerciseId", checkApiResponse.Result.Id);
                        HttpContext.Session.SetInt32("SelectedGroupId", groupId);
                        ViewBag.GroupId = groupId;
                        return RedirectToAction(nameof(Details), new { id = groupId });
                    }
                }

                var response = await _httpClient.PostAsJsonAsync($"{_apiUrl}/AccountExercises", new AccountExerciseDTO
                {
                    AccountID = accountId,
                    ExerciseGroupsID = groupId
                });

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<AccountExerciseDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = $"Lỗi khi lưu nhóm: {response.StatusCode}. Chi tiết: {json}";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(Details), new { id = groupId });
                }

                if (apiResponse?.Code != "1000" || apiResponse.Result == null)
                {
                    ViewBag.Message = "Không thể lưu thông tin nhóm.";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(Details), new { id = groupId });
                }

                HttpContext.Session.SetInt32("AccountExerciseId", apiResponse.Result.Id);
                HttpContext.Session.SetInt32("SelectedGroupId", groupId);
                ViewBag.GroupId = groupId;
                ViewBag.Message = "Đã lưu thông tin nhóm thành công.";
                ViewBag.MessageType = "success";
                return RedirectToAction(nameof(Details), new { id = groupId });
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Lỗi hệ thống: " + ex.Message;
                ViewBag.MessageType = "error";
                return RedirectToAction(nameof(Details), new { id = groupId });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SelectExercise(int exerciseGroupExercisesId)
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
                var accountExerciseId = HttpContext.Session.GetInt32("AccountExerciseId");
                var groupId = HttpContext.Session.GetInt32("SelectedGroupId") ?? 0;
                if (accountExerciseId == null || groupId == 0)
                {
                    ViewBag.Message = "Vui lòng chọn nhóm trước.";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(Index));
                }

                var checkResponse = await _httpClient.GetAsync($"{_apiUrl}/ExerciseGroupDetails?accountExerciseId={accountExerciseId.Value}&exerciseGroupExercisesId={exerciseGroupExercisesId}");
                if (checkResponse.IsSuccessStatusCode)
                {
                    var checkJson = await checkResponse.Content.ReadAsStringAsync();
                    var checkApiResponse = JsonSerializer.Deserialize<APIResponse<ExerciseGroupDetailDTO>>(checkJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (checkApiResponse?.Code == "1000" && checkApiResponse.Result != null)
                    {
                        HttpContext.Session.SetInt32("ExerciseGroupDetailId", checkApiResponse.Result.Id);
                        HttpContext.Session.SetInt32("ExerciseId", exerciseGroupExercisesId);
                        ViewBag.GroupId = groupId;
                        return RedirectToAction(nameof(ExerciseDetails), new { exerciseId = exerciseGroupExercisesId });
                    }
                }

                var response = await _httpClient.PostAsJsonAsync($"{_apiUrl}/ExerciseGroupDetails", new ExerciseGroupDetailDTO
                {
                    AccountExerciseId = accountExerciseId.Value,
                    ExerciseGroupExercisesId = exerciseGroupExercisesId,
                    Status = "NotStarted"
                });

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<ExerciseGroupDetailDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (!response.IsSuccessStatusCode)
                {
                    if (apiResponse?.Code == "1004")
                    {
                        HttpContext.Session.SetInt32("ExerciseGroupDetailId", apiResponse.Result?.Id ?? 0);
                        HttpContext.Session.SetInt32("ExerciseId", exerciseGroupExercisesId);
                        ViewBag.GroupId = groupId;
                        return RedirectToAction(nameof(ExerciseDetails), new { exerciseId = exerciseGroupExercisesId });
                    }

                    ViewBag.Message = $"Lỗi khi lưu bài tập: {response.StatusCode}. Chi tiết: {json}";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(ExerciseDetails), new { exerciseId = exerciseGroupExercisesId });
                }

                if (apiResponse?.Code != "1000" || apiResponse.Result == null)
                {
                    ViewBag.Message = "Không thể lưu thông tin bài tập.";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(ExerciseDetails), new { exerciseId = exerciseGroupExercisesId });
                }

                HttpContext.Session.SetInt32("ExerciseGroupDetailId", apiResponse.Result.Id);
                HttpContext.Session.SetInt32("ExerciseId", exerciseGroupExercisesId);
                ViewBag.GroupId = groupId;
                ViewBag.Message = "Đã lưu thông tin bài tập thành công.";
                ViewBag.MessageType = "success";
                return RedirectToAction(nameof(ExerciseDetails), new { exerciseId = exerciseGroupExercisesId });
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Lỗi hệ thống: " + ex.Message;
                ViewBag.MessageType = "error";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public async Task<IActionResult> SelectExerciseAndUpdate(int exerciseGroupExercisesId)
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
                var accountExerciseId = HttpContext.Session.GetInt32("AccountExerciseId");
                var groupId = HttpContext.Session.GetInt32("SelectedGroupId") ?? 0;
                if (accountExerciseId == null || groupId == 0)
                {
                    ViewBag.Message = "Vui lòng chọn nhóm trước.";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(Index));
                }

                var checkResponse = await _httpClient.GetAsync($"{_apiUrl}/ExerciseGroupDetails?accountExerciseId={accountExerciseId.Value}&exerciseGroupExercisesId={exerciseGroupExercisesId}");
                if (checkResponse.IsSuccessStatusCode)
                {
                    var checkJson = await checkResponse.Content.ReadAsStringAsync();
                    var checkApiResponse = JsonSerializer.Deserialize<APIResponse<ExerciseGroupDetailDTO>>(checkJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (checkApiResponse?.Code == "1000" && checkApiResponse.Result != null)
                    {
                        HttpContext.Session.SetInt32("ExerciseGroupDetailId", checkApiResponse.Result.Id);
                        HttpContext.Session.SetInt32("ExerciseId", exerciseGroupExercisesId);
                        ViewBag.GroupId = groupId;
                        return RedirectToAction(nameof(ExerciseDetails), new { exerciseId = exerciseGroupExercisesId });
                    }
                }

                var response = await _httpClient.PostAsJsonAsync($"{_apiUrl}/ExerciseGroupDetails", new ExerciseGroupDetailDTO
                {
                    AccountExerciseId = accountExerciseId.Value,
                    ExerciseGroupExercisesId = exerciseGroupExercisesId,
                    Status = "NotStarted"
                });

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<ExerciseGroupDetailDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (!response.IsSuccessStatusCode)
                {
                    if (apiResponse?.Code == "1004")
                    {
                        HttpContext.Session.SetInt32("ExerciseGroupDetailId", apiResponse.Result?.Id ?? 0);
                        HttpContext.Session.SetInt32("ExerciseId", exerciseGroupExercisesId);
                        ViewBag.GroupId = groupId;
                        return RedirectToAction(nameof(ExerciseDetails), new { exerciseId = exerciseGroupExercisesId });
                    }

                    ViewBag.Message = $"Lỗi khi lưu bài tập: {response.StatusCode}. Chi tiết: {json}";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(ExerciseDetails), new { exerciseId = exerciseGroupExercisesId });
                }

                if (apiResponse?.Code != "1000" || apiResponse.Result == null)
                {
                    ViewBag.Message = "Không thể lưu thông tin bài tập.";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(ExerciseDetails), new { exerciseId = exerciseGroupExercisesId });
                }

                HttpContext.Session.SetInt32("ExerciseGroupDetailId", apiResponse.Result.Id);
                HttpContext.Session.SetInt32("ExerciseId", exerciseGroupExercisesId);
                ViewBag.GroupId = groupId;
                ViewBag.Message = "Đã lưu thông tin bài tập thành công.";
                ViewBag.MessageType = "success";
                return RedirectToAction(nameof(ExerciseDetails), new { exerciseId = exerciseGroupExercisesId });
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Lỗi hệ thống: " + ex.Message;
                ViewBag.MessageType = "error";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public IActionResult UpdateSession(int exerciseId, int exerciseGroupDetailId)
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
                HttpContext.Session.SetInt32("ExerciseId", exerciseId);
                HttpContext.Session.SetInt32("ExerciseGroupDetailId", exerciseGroupDetailId);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating session: {ex.Message}");
                return Json(new { success = false, error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateExercise(int exerciseGroupDetailId, string status, int? groupId = null, int? exerciseId = null)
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
                if (exerciseGroupDetailId <= 0)
                {
                    var sessionExId = HttpContext.Session.GetInt32("ExerciseGroupDetailId");
                    if (sessionExId == null || sessionExId <= 0)
                    {
                        ViewBag.Message = "exerciseGroupDetailId không hợp lệ.";
                        ViewBag.MessageType = "error";
                        return RedirectToAction(nameof(Index));
                    }
                    exerciseGroupDetailId = sessionExId.Value;
                }

                var verifyResponse = await _httpClient.GetAsync($"{_apiUrl}/ExerciseGroupDetails/{exerciseGroupDetailId}");
                if (!verifyResponse.IsSuccessStatusCode)
                {
                    var errorContent = await verifyResponse.Content.ReadAsStringAsync();
                    ViewBag.Message = $"Không thể xác minh exerciseGroupDetailId: {verifyResponse.StatusCode}. Chi tiết: {errorContent}";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(Index));
                }

                var verifyJson = await verifyResponse.Content.ReadAsStringAsync();
                var verifyApiResponse = JsonSerializer.Deserialize<APIResponse<ExerciseGroupDetailDTO>>(verifyJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (verifyApiResponse?.Code != "1000" || verifyApiResponse.Result == null)
                {
                    ViewBag.Message = "Không tìm thấy bản ghi exerciseGroupDetailId.";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(Index));
                }

                if (exerciseId.HasValue && verifyApiResponse.Result.ExerciseGroupExercisesId != exerciseId.Value)
                {
                    ViewBag.Message = "exerciseGroupDetailId không khớp với bài tập hiện tại.";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(ExerciseDetails), new { exerciseId = exerciseId });
                }

                var response = await _httpClient.PutAsJsonAsync($"{_apiUrl}/ExerciseGroupDetails/{exerciseGroupDetailId}", new ExerciseGroupDetailDTO
                {
                    Id = exerciseGroupDetailId,
                    Status = status,
                    AccountExerciseId = verifyApiResponse.Result.AccountExerciseId,
                    ExerciseGroupExercisesId = verifyApiResponse.Result.ExerciseGroupExercisesId
                });

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    ViewBag.Message = $"Lỗi khi cập nhật bài tập: {response.StatusCode}. Chi tiết: {errorContent}";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(Index));
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<ExerciseGroupDetailDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiResponse?.Code != "1000" || apiResponse.Result == null)
                {
                    ViewBag.Message = "Không thể cập nhật thông tin bài tập.";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(Index));
                }

                ViewBag.Message = "Đã cập nhật thông tin bài tập thành công.";
                ViewBag.MessageType = "success";

                var redirectGroupId = groupId ?? HttpContext.Session.GetInt32("SelectedGroupId") ?? 0;
                Console.WriteLine($"Redirecting with status: {status}, groupId: {redirectGroupId}, exerciseGroupDetailId: {exerciseGroupDetailId}, exerciseId: {exerciseId}");
                if (redirectGroupId <= 0)
                {
                    ViewBag.Message = "Không thể xác định groupId để quay lại. Vui lòng chọn nhóm lại.";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(Index));
                }

                if (status == "Completed")
                {
                    // Thay vì redirect sang Details, reload trang ExerciseDetails với exerciseId hiện tại
                    return RedirectToAction(nameof(ExerciseDetails), new { exerciseId = exerciseId ?? HttpContext.Session.GetInt32("ExerciseId") });
                }
                else if (status == "NotStarted")
                {
                    return RedirectToAction(nameof(ExerciseDetails), new { exerciseId = exerciseId ?? HttpContext.Session.GetInt32("ExerciseId") });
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

        private async Task<APIResponse<string>> CheckExerciseStatus(int accountExerciseId, int exerciseGroupExercisesId)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            
            try
            {
                if (accountExerciseId <= 0 || exerciseGroupExercisesId <= 0)
                {
                    return new APIResponse<string>
                    {
                        Code = "1001",
                        Result = "NotStarted"
                    };
                }

                var response = await _httpClient.GetAsync($"{_apiUrl}/ExerciseGroupDetails/status?accountExerciseId={accountExerciseId}&exerciseGroupExercisesId={exerciseGroupExercisesId}");
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Status check failed: {response.StatusCode}, Details: {errorContent}");
                    return new APIResponse<string>
                    {
                        Code = "1001",
                        Result = "NotStarted"
                    };
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<string>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiResponse?.Code != "1000" || apiResponse.Result == null)
                {
                    Console.WriteLine($"Invalid API response: Code={apiResponse?.Code}, Result={apiResponse?.Result}");
                    return new APIResponse<string>
                    {
                        Code = apiResponse?.Code ?? "1001",
                        Result = "NotStarted"
                    };
                }

                return apiResponse;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in CheckExerciseStatus: {ex.Message}");
                return new APIResponse<string>
                {
                    Code = "1001",
                    Result = "NotStarted"
                };
            }
        }
    }

    public class APIResponse<T>
    {
        public string Code { get; set; }
        public T Result { get; set; }
    }
}