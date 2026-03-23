using GFY_GymForYou.Models.DTOs;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text;
using GFY_GymForYou.HttpResponse;

namespace GFY_GymForYou.Controllers.Transactions
{
    public class VipPackageController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl;

        public VipPackageController(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiUrl = configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5214/apigateway";
        }

        private (bool IsAuthenticated, int AccountId, int Role) GetUserInfo()
        {
            var accountId = string.IsNullOrEmpty(HttpContext.Session.GetString("AccountID"))
                ? 0
                : int.Parse(HttpContext.Session.GetString("AccountID"));
            var role = string.IsNullOrEmpty(HttpContext.Session.GetString("RoleID"))
                ? 0
                : int.Parse(HttpContext.Session.GetString("RoleID"));
            var isAuthenticated = accountId > 0;
            return (isAuthenticated, accountId, role);
        }

        private async Task RefreshTokenIfNeeded()
        {
            var token = HttpContext.Session.GetString("JWTToken");
            var refreshToken = HttpContext.Session.GetString("RefreshToken");
            var tokenExpiry = DateTime.TryParse(HttpContext.Session.GetString("TokenExpiry"), out var expiry) ? expiry : DateTime.MinValue;

            Console.WriteLine($"Token expiry: {tokenExpiry}, Current time: {DateTime.Now}");
            if (string.IsNullOrEmpty(token) || tokenExpiry.AddMinutes(5) <= DateTime.Now)
            {
                Console.WriteLine("Token expired or missing, attempting to refresh");
                if (!string.IsNullOrEmpty(refreshToken))
                {
                    var refreshContent = new StringContent(JsonSerializer.Serialize(new { RefreshToken = refreshToken }), Encoding.UTF8, "application/json");
                    var refreshResponse = await _httpClient.PostAsync($"{_apiUrl}/Authentication/RefeshToken", refreshContent);

                    if (refreshResponse.IsSuccessStatusCode)
                    {
                        var refreshJson = await refreshResponse.Content.ReadAsStringAsync();
                        var refreshData = JsonSerializer.Deserialize<APIResponse<ApplicationUser>>(refreshJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                        if (refreshData?.Code == "1000")
                        {
                            token = refreshData.Result.Token;
                            HttpContext.Session.SetString("JWTToken", token);
                            HttpContext.Session.SetString("RefreshToken", refreshData.Result.RefreshToken);
                            HttpContext.Session.SetString("TokenExpiry", refreshData.Result.RefreshTokenExpiryTime.ToString());
                            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                            Console.WriteLine("Token refreshed successfully");
                        }
                        else
                        {
                            Console.WriteLine("Token refresh failed, logging out");
                            await LogoutSession();
                        }
                    }
                    else
                    {
                        Console.WriteLine("Token refresh request failed, logging out");
                        await LogoutSession();
                    }
                }
                else
                {
                    Console.WriteLine("No refresh token available, logging out");
                    await LogoutSession();
                }
            }
            else
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                Console.WriteLine("Token is valid, proceeding with request");
            }
        }

        private async Task LogoutSession()
        {
            HttpContext.Response.Clear();
            HttpContext.Session.Clear();
            _httpClient.DefaultRequestHeaders.Clear();
            await HttpContext.SignOutAsync();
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
      try
			{
				var (isAuthenticated, accountId, role) = GetUserInfo();

				ViewBag.AccountId = accountId;
				ViewBag.Role = role;
				ViewBag.IsAuthenticated = isAuthenticated;

				var response = await _httpClient.GetAsync($"{_apiUrl}/VipPackages/GetAll");
				if (!response.IsSuccessStatusCode)
				{
					TempData["Message"] = "Unable to load VIP package list. Status code: " + response.StatusCode;
					TempData["MessageType"] = "error";
					return View("~/Views/VipPackage/Index.cshtml", new List<VipPackageDTO>());
				}

				var json = await response.Content.ReadAsStringAsync();
				var apiResponse = JsonSerializer.Deserialize<APIResponse<List<VipPackageDTO>>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

				if (apiResponse?.Code != "1000" || apiResponse.Result == null)
				{
					TempData["Message"] = apiResponse?.Code switch
					{
						"1001" => "No VIP packages found.",
						"1003" => "API system error.",
						_ => "API returned an error. Error code: " + (apiResponse?.Code ?? "Unknown")
					};
					TempData["MessageType"] = "error";
					return View("~/Views/VipPackage/Index.cshtml", new List<VipPackageDTO>());
				}

				// Add cart count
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
					Console.WriteLine("Error retrieving cart: " + ex.Message);
				}
				//--------------------------

				return View("~/Views/VipPackage/Index.cshtml", apiResponse.Result);
			}
			catch (HttpRequestException ex)
			{
				TempData["Message"] = "API connection error: " + ex.Message;
				TempData["MessageType"] = "error";
				return View("~/Views/VipPackage/Index.cshtml", new List<VipPackageDTO>());
			}
			catch (Exception ex)
			{
				TempData["Message"] = "System error: " + ex.Message;
				TempData["MessageType"] = "error";
				return View("~/Views/VipPackage/Index.cshtml", new List<VipPackageDTO>());
			}
		}

		public async Task<IActionResult> ManageVipPackages()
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
				var (isAuthenticated, accountId, role) = GetUserInfo();

				if (!isAuthenticated || role != 1) // Only admin (role 1) can access
				{
					TempData["Message"] = "You do not have permission to access the VIP package management page!";
					TempData["MessageType"] = "error";
					return RedirectToAction("Index");
				}

				await RefreshTokenIfNeeded();

				var response = await _httpClient.GetAsync($"{_apiUrl}/VipPackages/GetAll");
				if (!response.IsSuccessStatusCode)
				{
					TempData["Message"] = "Unable to load VIP package list. Status code: " + response.StatusCode;
					TempData["MessageType"] = "error";
					return View("~/Views/VipPackage/ManageVipPackages.cshtml", new List<VipPackageDTO>());
				}

				var json = await response.Content.ReadAsStringAsync();
				var apiResponse = JsonSerializer.Deserialize<APIResponse<List<VipPackageDTO>>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

				if (apiResponse?.Code != "1000" || apiResponse.Result == null)
				{
					TempData["Message"] = apiResponse?.Code switch
					{
						"1001" => "No VIP packages found.",
						"1003" => "API system error.",
						_ => "API returned an error. Error code: " + (apiResponse?.Code ?? "Unknown")
					};
					TempData["MessageType"] = "error";
					return View("~/Views/VipPackage/ManageVipPackages.cshtml", new List<VipPackageDTO>());
				}

				return View("~/Views/VipPackage/ManageVipPackages.cshtml", apiResponse.Result);
			}
			catch (HttpRequestException ex)
			{
				TempData["Message"] = "API connection error: " + ex.Message;
				TempData["MessageType"] = "error";
				return View("~/Views/VipPackage/ManageVipPackages.cshtml", new List<VipPackageDTO>());
			}
			catch (Exception ex)
			{
				TempData["Message"] = "System error: " + ex.Message;
				TempData["MessageType"] = "error";
				return View("~/Views/VipPackage/ManageVipPackages.cshtml", new List<VipPackageDTO>());
			}
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create([FromBody] VipPackageCRUDDTO vipPackage)
		{
			ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
      var (isAuthenticated, _, role) = GetUserInfo();
			if (!isAuthenticated)
			{
				return Json(new { success = false, error = "Please log in to create a VIP package!" });
			}

			if (role != 1)
			{
				return Json(new { success = false, error = "You do not have permission to create a VIP package!" });
			}

			Console.WriteLine($"Received data: Name={vipPackage.Name}, Description={vipPackage.Description}, Price={vipPackage.Price}, DurationDays={vipPackage.DurationDays}");

			if (!ModelState.IsValid)
			{
				var errors = ModelState.Values.SelectMany(v => v.Errors)
					.Select(e => e.ErrorMessage)
					.ToList();
				return Json(new { success = false, error = "Invalid data: " + string.Join(", ", errors) });
			}

			vipPackage.CreateAt = DateTime.Now;
			vipPackage.ID = 0; // Set ID = 0 to ensure API creates new

			await RefreshTokenIfNeeded();

			try
			{
				var content = new StringContent(JsonSerializer.Serialize(vipPackage), Encoding.UTF8, "application/json");
				var response = await _httpClient.PostAsync($"{_apiUrl}/VipPackages/Add", content);

				var rawResponse = await response.Content.ReadAsStringAsync();
				Console.WriteLine($"API response: {rawResponse}");

				if (!response.IsSuccessStatusCode)
				{
					try
					{
						var apiResponse = JsonSerializer.Deserialize<APIResponse<VipPackageCRUDDTO>>(rawResponse, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
						var error = apiResponse?.Code switch
						{
							"1003" => "Error adding VIP package.",
							_ => "Error adding VIP package. Status code: " + response.StatusCode + ". Content: " + rawResponse
						};
						return Json(new { success = false, error = error });
					}
					catch (JsonException)
					{
						return Json(new { success = false, error = "System error: API returned invalid data. Content: " + rawResponse });
					}
				}

				return Json(new { success = true, result = "VIP package added successfully!" });
			}
			catch (Exception ex)
			{
				return Json(new { success = false, error = "System error: " + ex.Message });
			}
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit([FromBody] VipPackageCRUDDTO vipPackage)
		{
			ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
      var (isAuthenticated, _, role) = GetUserInfo();
			if (!isAuthenticated)
			{
				return Json(new { success = false, error = "Please log in to edit a VIP package!" });
			}

			if (role != 1)
			{
				return Json(new { success = false, error = "You do not have permission to edit a VIP package!" });
			}

			Console.WriteLine($"Received data: ID={vipPackage.ID}, Name={vipPackage.Name}, Description={vipPackage.Description}, Price={vipPackage.Price}, DurationDays={vipPackage.DurationDays}");

			if (!ModelState.IsValid)
			{
				var errors = ModelState.Values.SelectMany(v => v.Errors)
					.Select(e => e.ErrorMessage)
					.ToList();
				return Json(new { success = false, error = "Invalid data: " + string.Join(", ", errors) });
			}

			await RefreshTokenIfNeeded();

			try
			{
				var content = new StringContent(JsonSerializer.Serialize(vipPackage), Encoding.UTF8, "application/json");
				var response = await _httpClient.PutAsync($"{_apiUrl}/VipPackages/Edit", content);

				var rawResponse = await response.Content.ReadAsStringAsync();
				Console.WriteLine($"API response: {rawResponse}");

				if (!response.IsSuccessStatusCode)
				{
					try
					{
						var apiResponse = JsonSerializer.Deserialize<APIResponse<VipPackageCRUDDTO>>(rawResponse, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
						var error = apiResponse?.Code switch
						{
							"1001" => "VIP package not found.",
							"1003" => "Error updating VIP package.",
							_ => "Error updating VIP package. Status code: " + response.StatusCode + ". Content: " + rawResponse
						};
						return Json(new { success = false, error = error });
					}
					catch (JsonException)
					{
						return Json(new { success = false, error = "System error: API returned invalid data. Content: " + rawResponse });
					}
				}

				return Json(new { success = true, result = "VIP package updated successfully!" });
			}
			catch (Exception ex)
			{
				return Json(new { success = false, error = "System error: " + ex.Message });
			}
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Delete(int id)
		{
			ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
      var (isAuthenticated, accountId, role) = GetUserInfo();
			if (!isAuthenticated)
			{
				return Json(new { success = false, message = "Please log in to delete a VIP package!" });
			}

			await RefreshTokenIfNeeded();

			try
			{
				// Check VIP package information before deletion
				var getResponse = await _httpClient.GetAsync($"{_apiUrl}/VipPackages/GetById/{id}");
				if (!getResponse.IsSuccessStatusCode)
				{
					return Json(new { success = false, message = $"VIP package not found. Status code: {getResponse.StatusCode}" });
				}

				var json = await getResponse.Content.ReadAsStringAsync();
				var apiResponse = JsonSerializer.Deserialize<APIResponse<VipPackageDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
				if (apiResponse == null || apiResponse.Result == null)
				{
					return Json(new { success = false, message = "Unable to deserialize VIP package data from API." });
				}
				var vipPackage = apiResponse.Result;

				// Check deletion permission
				if (role != 1) // If not Admin (role 1)
				{
					// Additional permission logic can be extended here if needed (e.g., check owner)
					return Json(new { success = false, message = "You do not have permission to delete a VIP package!" });
				}

				// Delete VIP package
				var response = await _httpClient.DeleteAsync($"{_apiUrl}/VipPackages/Delete/{id}");
				if (!response.IsSuccessStatusCode)
				{
					var deleteJson = await response.Content.ReadAsStringAsync();
					var deleteApiResponse = string.IsNullOrEmpty(deleteJson)
						? null
						: JsonSerializer.Deserialize<APIResponse<object>>(deleteJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

					var message = deleteApiResponse?.Code switch
					{
						"1001" => "VIP package not found.",
						"1003" => "Error deleting VIP package.",
						_ => $"Error deleting VIP package. Status code: {response.StatusCode}"
					};
					return Json(new { success = false, message = message ?? "Unknown error deleting VIP package." });
				}

				return RedirectToAction("ManageVipPackages", "VipPackage");
			}
			catch (Exception ex)
			{
				return Json(new { success = false, message = "System error: " + ex.Message });
			}
		}

	}
}