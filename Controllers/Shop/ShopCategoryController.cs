using GFY_GymForYou.Models.DTOs;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text;
using GFY_GymForYou.HttpResponse;
using GFY_GymForYou.Models.DTOs;
using GFY_GymForYou.Controllers;

namespace GFY_GymForYou.Controllers
{
    public class ShopCategoryController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl;

        public ShopCategoryController(HttpClient httpClient, IConfiguration configuration)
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


		public async Task<IActionResult> ManageShopCategories()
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
					TempData["Message"] = "You do not have permission to access the shop category management page!";
					TempData["MessageType"] = "error";
					return RedirectToAction("Index");
				}

				await RefreshTokenIfNeeded();

				var response = await _httpClient.GetAsync($"{_apiUrl}/ShopCategories/GetAll");
				if (!response.IsSuccessStatusCode)
				{
					TempData["Message"] = "Unable to load the list of shop categories. Status code: " + response.StatusCode;
					TempData["MessageType"] = "error";
					return View("~/Views/ShopCategory/ManageShopCategories.cshtml", new List<ShopCategoryDTO>());
				}

				var json = await response.Content.ReadAsStringAsync();
				var apiResponse = JsonSerializer.Deserialize<APIResponse<List<ShopCategoryDTO>>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

				if (apiResponse?.Code != "1000" || apiResponse.Result == null)
				{
					TempData["Message"] = apiResponse?.Code switch
					{
						"1001" => "Shop categories not found.",
						"1003" => "System error from API.",
						_ => "API returned an error. Error code: " + (apiResponse?.Code ?? "Unknown")
					};
					TempData["MessageType"] = "error";
					return View("~/Views/ShopCategory/ManageShopCategories.cshtml", new List<ShopCategoryDTO>());
				}

				return View("~/Views/ShopCategory/ManageShopCategories.cshtml", apiResponse.Result);
			}
			catch (HttpRequestException ex)
			{
				TempData["Message"] = "API connection error: " + ex.Message;
				TempData["MessageType"] = "error";
				return View("~/Views/ShopCategory/ManageShopCategories.cshtml", new List<ShopCategoryDTO>());
			}
			catch (Exception ex)
			{
				TempData["Message"] = "System error: " + ex.Message;
				TempData["MessageType"] = "error";
				return View("~/Views/ShopCategory/ManageShopCategories.cshtml", new List<ShopCategoryDTO>());
			}
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create([FromBody] ShopCategoryCRUDDTO shopCategory)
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
				return Json(new { success = false, error = "Please log in to create a shop category!" });
			}

			if (role != 1)
			{
				return Json(new { success = false, error = "You do not have permission to create a shop category!" });
			}

			Console.WriteLine($"Received data: Name={shopCategory.Name}, Description={shopCategory.Description}, Status={shopCategory.Status}");

			if (!ModelState.IsValid)
			{
				var errors = ModelState.Values.SelectMany(v => v.Errors)
					.Select(e => e.ErrorMessage)
					.ToList();
				return Json(new { success = false, error = "Invalid data: " + string.Join(", ", errors) });
			}

			shopCategory.Id = 0; // Ensure Id = 0 so API generates a new one

			await RefreshTokenIfNeeded();

			try
			{
				var content = new StringContent(JsonSerializer.Serialize(shopCategory), Encoding.UTF8, "application/json");
				var response = await _httpClient.PostAsync($"{_apiUrl}/ShopCategories/Add", content);

				var rawResponse = await response.Content.ReadAsStringAsync();
				Console.WriteLine($"API Response: {rawResponse}");

				if (!response.IsSuccessStatusCode)
				{
					try
					{
						var apiResponse = JsonSerializer.Deserialize<APIResponse<ShopCategoryCRUDDTO>>(rawResponse, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
						var error = apiResponse?.Code switch
						{
							"1003" => "Error while adding shop category.",
							_ => "Error while adding shop category. Status code: " + response.StatusCode + ". Content: " + rawResponse
						};
						return Json(new { success = false, error = error });
					}
					catch (JsonException)
					{
						return Json(new { success = false, error = "System error: API returned invalid data. Content: " + rawResponse });
					}
				}

				return Json(new { success = true, result = "Shop category added successfully!" });
			}
			catch (Exception ex)
			{
				return Json(new { success = false, error = "System error: " + ex.Message });
			}
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit([FromBody] ShopCategoryCRUDDTO shopCategory)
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
				return Json(new { success = false, error = "Please log in to edit the shop category!" });
			}

			if (role != 1)
			{
				return Json(new { success = false, error = "You do not have permission to edit the shop category!" });
			}

			Console.WriteLine($"Received data: Id={shopCategory.Id}, Name={shopCategory.Name}, Description={shopCategory.Description}, Status={shopCategory.Status}");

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
				var content = new StringContent(JsonSerializer.Serialize(shopCategory), Encoding.UTF8, "application/json");
				var response = await _httpClient.PutAsync($"{_apiUrl}/ShopCategories/Edit", content);

				var rawResponse = await response.Content.ReadAsStringAsync();
				Console.WriteLine($"API Response: {rawResponse}");

				if (!response.IsSuccessStatusCode)
				{
					try
					{
						var apiResponse = JsonSerializer.Deserialize<APIResponse<ShopCategoryCRUDDTO>>(rawResponse, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
						var error = apiResponse?.Code switch
						{
							"1001" => "Shop category not found.",
							"1003" => "Error while updating shop category.",
							_ => "Error while updating shop category. Status code: " + response.StatusCode + ". Content: " + rawResponse
						};
						return Json(new { success = false, error = error });
					}
					catch (JsonException)
					{
						return Json(new { success = false, error = "System error: API returned invalid data. Content: " + rawResponse });
					}
				}

				return Json(new { success = true, result = "Shop category updated successfully!" });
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
      var (isAuthenticated, _, role) = GetUserInfo();
			if (!isAuthenticated)
			{
				return Json(new { success = false, message = "Please log in to delete the shop category!" });
			}

			await RefreshTokenIfNeeded();

			try
			{
				// Check shop category details before deleting
				var getResponse = await _httpClient.GetAsync($"{_apiUrl}/ShopCategories/GetById/{id}");
				if (!getResponse.IsSuccessStatusCode)
				{
					return Json(new { success = false, message = $"Shop category not found. Status code: {getResponse.StatusCode}" });
				}

				var json = await getResponse.Content.ReadAsStringAsync();
				var apiResponse = JsonSerializer.Deserialize<APIResponse<ShopCategoryDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
				if (apiResponse == null || apiResponse.Result == null)
				{
					return Json(new { success = false, message = "Unable to deserialize shop category data from API." });
				}

				// Check delete permission
				if (role != 1) // If not Admin (role 1)
				{
					return Json(new { success = false, message = "You do not have permission to delete the shop category!" });
				}

				// Delete shop category
				var response = await _httpClient.DeleteAsync($"{_apiUrl}/ShopCategories/Delete/{id}");
				if (!response.IsSuccessStatusCode)
				{
					var deleteJson = await response.Content.ReadAsStringAsync();
					var deleteApiResponse = string.IsNullOrEmpty(deleteJson)
						? null
						: JsonSerializer.Deserialize<APIResponse<object>>(deleteJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

					var message = deleteApiResponse?.Code switch
					{
						"1001" => "Shop category not found.",
						"1003" => "Error while deleting shop category.",
						_ => $"Error while deleting shop category. Status code: {response.StatusCode}"
					};
					return Json(new { success = false, message = message ?? "Unknown error while deleting shop category." });
				}

				return RedirectToAction("ManageShopCategories", "ShopCategory", new { success = true, message = "Shop category deleted successfully!" });
			}
			catch (Exception ex)
			{
				return Json(new { success = false, message = "System error: " + ex.Message });
			}
		}

	}
}