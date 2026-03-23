using GFY_GymForYou.HttpResponse;
using GFY_GymForYou.Models.DTOs;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace GFY_GymForYou.Controllers
{
	public class ShopController : Controller
	{
		private readonly HttpClient _httpClient;
		private readonly string _apiUrl;

		public ShopController(HttpClient httpClient, IConfiguration configuration)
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
					try
					{
						var refreshContent = new StringContent(JsonSerializer.Serialize(new { RefreshToken = refreshToken }), Encoding.UTF8, "application/json");
						var refreshResponse = await _httpClient.PostAsync($"{_apiUrl}/Authentication/RefreshToken", refreshContent);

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
								Console.WriteLine($"Token refresh failed: Code = {refreshData?.Code}, Message = {refreshData}");
								throw new Exception($"Token refresh failed: {refreshData}");
							}
						}
						else
						{
							Console.WriteLine($"Token refresh request failed: StatusCode = {refreshResponse.StatusCode}, Reason = {refreshResponse.ReasonPhrase}");
							throw new Exception($"Token refresh request failed: {refreshResponse.StatusCode}");
						}
					}
					catch (Exception ex)
					{
						Console.WriteLine($"Error refreshing token: {ex.Message}");
						await LogoutSession();
						TempData["Message"] = "Session expired. Please log in again!";
						TempData["MessageType"] = "error";
						throw;
					}
				}
				else
				{
					Console.WriteLine("No refresh token available, logging out");
					await LogoutSession();
					TempData["Message"] = "Session expired. Please log in again!";
					TempData["MessageType"] = "error";
					throw new Exception("No refresh token available");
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

		public async Task<IActionResult> Index(int paged = 1, string orderby = "menu_order")
		{
			ViewBag.Message = "";
			ViewBag.MessageType = "";

			var token = HttpContext.Session.GetString("JWTToken");
			var userJson = HttpContext.Session.GetString("UserInfo");

			if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
			{
				TempData["Message"] = "Please log in to access the shop!";
				TempData["MessageType"] = "error";
				return RedirectToAction("Login", "Authentication");
			}

			try
			{
				var (isAuthenticated, accountId, _) = GetUserInfo();
				if (!isAuthenticated)
				{
					TempData["Message"] = "Please log in to view the shop list!";
					TempData["MessageType"] = "error";
					return RedirectToAction("Index", "Home");
				}

				await RefreshTokenIfNeeded();

				ViewBag.AccountId = accountId.ToString();
				ViewBag.JWTToken = HttpContext.Session.GetString("JWTToken");
				ViewBag.CartCount = 0;
				if (accountId > 0)
				{
					try
					{
						_httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", HttpContext.Session.GetString("JWTToken"));
						var cartRes = await _httpClient.GetAsync($"{_apiUrl}/Cart/GetCartCount/{accountId}");
						var cartJson = await cartRes.Content.ReadAsStringAsync();
						Console.WriteLine($"GetCartCount API Response: {cartJson}");

						if (cartRes.IsSuccessStatusCode)
						{
							var cartApi = JsonSerializer.Deserialize<APIResponse<int>>(cartJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
							if (cartApi?.Code == "1000")
							{
								ViewBag.CartCount = cartApi.Result;
								Console.WriteLine($"Cart count retrieved: {cartApi.Result} for AccountID: {accountId}");
							}
							else
							{
								Console.WriteLine($"API GetCartCount failed: Code = {cartApi?.Code}, Message = {cartApi}");
							}
						}
						else
						{
							Console.WriteLine($"API GetCartCount failed: StatusCode = {cartRes.StatusCode}, Reason = {cartRes.ReasonPhrase}");
						}
					}
					catch (Exception ex)
					{
						Console.WriteLine($"Error calling GetCartCount API: {ex.Message}");
					}
				}

				var response = await _httpClient.GetAsync($"{_apiUrl}/Shops/GetAll");
				if (!response.IsSuccessStatusCode)
				{
					TempData["Message"] = $"Unable to load shop list. Status code: {response.StatusCode}";
					TempData["MessageType"] = "error";
					return View("~/Views/Shop/Index.cshtml", new List<ShopDTO>());
				}

				var json = await response.Content.ReadAsStringAsync();
				var apiResponse = JsonSerializer.Deserialize<APIResponse<List<ShopDTO>>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

				if (apiResponse?.Code != "1000" || apiResponse.Result == null)
				{
					TempData["Message"] = apiResponse?.Code switch
					{
						"1001" => "No shops found.",
						"1003" => "System error from API.",
						_ => $"API returned an error. Error code: {apiResponse?.Code ?? "Unknown"}"
					};
					TempData["MessageType"] = "error";
					return View("~/Views/Shop/Index.cshtml", new List<ShopDTO>());
				}

				var shops = apiResponse.Result;
				const int pageSize = 9;
				var totalItems = shops.Count;
				var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);
				var pagedShops = shops.Skip((paged - 1) * pageSize).Take(pageSize).ToList();

				ViewBag.TotalItems = totalItems;
				ViewBag.TotalPages = totalPages;
				ViewBag.CurrentPage = paged;
				ViewBag.MinPrice = shops.Min(s => s.Price);
				ViewBag.MaxPrice = shops.Max(s => s.Price);
				ViewBag.Categories = shops.Select(s => new { Id = s.CategoryId, Name = s.CategoryName }).Distinct().ToList();
				ViewBag.CheapestProducts = shops.OrderBy(s => s.Price).Take(3).ToList();

				return View("~/Views/Shop/Index.cshtml", pagedShops);
			}
			catch (Exception ex)
			{
				TempData["Message"] = $"System error: {ex.Message}";
				TempData["MessageType"] = "error";
				return View("~/Views/Shop/Index.cshtml", new List<ShopDTO>());
			}
		}

		public async Task<IActionResult> ManageShops()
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
					TempData["Message"] = "You do not have permission to access the shop management page!";
					TempData["MessageType"] = "error";
					return RedirectToAction("Index", "Home");
				}

				await RefreshTokenIfNeeded();

				// Get shop list
				var shopResponse = await _httpClient.GetAsync($"{_apiUrl}/Shops/GetAll");
				if (!shopResponse.IsSuccessStatusCode)
				{
					TempData["Message"] = $"Unable to load shop list. Status code: {shopResponse.StatusCode}";
					TempData["MessageType"] = "error";
					return View("~/Views/Shop/ManageShops.cshtml", new List<ShopDTO>());
				}

				var shopJson = await shopResponse.Content.ReadAsStringAsync();
				var shopApiResponse = JsonSerializer.Deserialize<APIResponse<List<ShopDTO>>>(shopJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

				if (shopApiResponse?.Code != "1000" || shopApiResponse.Result == null)
				{
					TempData["Message"] = shopApiResponse?.Code switch
					{
						"1001" => "No shops found.",
						"1003" => "System error from API.",
						_ => $"API returned an error. Error code: {shopApiResponse?.Code ?? "Unknown"}"
					};
					TempData["MessageType"] = "error";
					return View("~/Views/Shop/ManageShops.cshtml", new List<ShopDTO>());
				}

				// Get category list
				var categoryResponse = await _httpClient.GetAsync($"{_apiUrl}/ShopCategories/GetAll");
				List<ShopCategoryDTO> categories = new List<ShopCategoryDTO>();

				if (categoryResponse.IsSuccessStatusCode)
				{
					var categoryJson = await categoryResponse.Content.ReadAsStringAsync();
					var categoryApiResponse = JsonSerializer.Deserialize<APIResponse<List<ShopCategoryDTO>>>(categoryJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

					if (categoryApiResponse?.Code == "1000" && categoryApiResponse.Result != null)
					{
						categories = categoryApiResponse.Result;
					}
					else
					{
						TempData["Message"] = "Unable to load category list.";
						TempData["MessageType"] = "error";
					}
				}
				else
				{
					TempData["Message"] = $"Unable to load category list. Status code: {categoryResponse.StatusCode}";
					TempData["MessageType"] = "error";
				}

				// Pass category list to ViewBag
				ViewBag.Categories = categories;

				return View("~/Views/Shop/ManageShops.cshtml", shopApiResponse.Result);
			}
			catch (HttpRequestException ex)
			{
				TempData["Message"] = $"API connection error: {ex.Message}";
				TempData["MessageType"] = "error";
				return View("~/Views/Shop/ManageShops.cshtml", new List<ShopDTO>());
			}
			catch (Exception ex)
			{
				TempData["Message"] = $"System error: {ex.Message}";
				TempData["MessageType"] = "error";
				return View("~/Views/Shop/ManageShops.cshtml", new List<ShopDTO>());
			}
		}

		public async Task<IActionResult> Detail(int id)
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
				var (isAuthenticated, _, _) = GetUserInfo();

				if (!isAuthenticated)
				{
					TempData["Message"] = "Please log in to view shop details!";
					TempData["MessageType"] = "error";
					return RedirectToAction("Index", "Home");
				}

				await RefreshTokenIfNeeded();

				var response = await _httpClient.GetAsync($"{_apiUrl}/Shops/GetById/{id}");
				if (!response.IsSuccessStatusCode)
				{
					TempData["Message"] = $"Unable to load shop details. Status code: {response.StatusCode}";
					TempData["MessageType"] = "error";
					return RedirectToAction("Index");
				}

				var json = await response.Content.ReadAsStringAsync();
				var apiResponse = JsonSerializer.Deserialize<APIResponse<ShopDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

				if (apiResponse?.Code != "1000" || apiResponse.Result == null)
				{
					TempData["Message"] = apiResponse?.Code switch
					{
						"1001" => "Shop not found.",
						"1003" => "System error from API.",
						_ => $"API returned an error. Error code: {apiResponse?.Code ?? "Unknown"}"
					};
					TempData["MessageType"] = "error";
					return RedirectToAction("Index");
				}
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
					Console.WriteLine($"Error retrieving cart: {ex.Message}");
				}

				// Get all products (except the current one)
				var allProductsResponse = await _httpClient.GetAsync($"{_apiUrl}/Shops/GetAll");
				if (allProductsResponse.IsSuccessStatusCode)
				{
					var allProductsJson = await allProductsResponse.Content.ReadAsStringAsync();
					var allProductsApiResponse = JsonSerializer.Deserialize<APIResponse<List<ShopDTO>>>(allProductsJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
					if (allProductsApiResponse?.Code == "1000" && allProductsApiResponse.Result != null)
					{
						var allProducts = allProductsApiResponse.Result.Where(p => p.Id != id).ToList();
						ViewBag.RelatedProducts = allProducts;
					}
				}

				return View("~/Views/Shop/Detail.cshtml", apiResponse.Result);
			}
			catch (HttpRequestException ex)
			{
				TempData["Message"] = $"API connection error: {ex.Message}";
				TempData["MessageType"] = "error";
				return RedirectToAction("Index");
			}
			catch (Exception ex)
			{
				TempData["Message"] = $"System error: {ex.Message}";
				TempData["MessageType"] = "error";
				return RedirectToAction("Index");
			}
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create([FromBody] ShopCRUDDTO shop)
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
				return Json(new { success = false, error = "Please log in to create a shop!" });
			}

			if (role != 1)
			{
				return Json(new { success = false, error = "You do not have permission to create a shop!" });
			}

			Console.WriteLine($"Received data: CategoryId={shop.CategoryId}, Name={shop.Name}, Description={shop.Description}, Weight={shop.Weight}, Dimensions={shop.Dimensions}, Image={shop.Image}, Price={shop.Price}, Quantity={shop.Quantity}, Status={shop.Status}");

			if (!ModelState.IsValid)
			{
				var errors = ModelState.Values.SelectMany(v => v.Errors)
					.Select(e => e.ErrorMessage)
					.ToList();
				return Json(new { success = false, error = "Invalid data: " + string.Join(", ", errors) });
			}

			shop.Id = 0; // Set Id = 0 to ensure API creates a new record

			await RefreshTokenIfNeeded();

			try
			{
				var content = new StringContent(JsonSerializer.Serialize(shop), Encoding.UTF8, "application/json");
				var response = await _httpClient.PostAsync($"{_apiUrl}/Shops/Add", content);

				var rawResponse = await response.Content.ReadAsStringAsync();
				Console.WriteLine($"API response: {rawResponse}");

				if (!response.IsSuccessStatusCode)
				{
					try
					{
						var apiResponse = JsonSerializer.Deserialize<APIResponse<ShopCRUDDTO>>(rawResponse, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
						var error = apiResponse?.Code switch
						{
							"1003" => "Error adding shop.",
							_ => $"Error adding shop. Status code: {response.StatusCode}. Content: {rawResponse}"
						};
						return Json(new { success = false, error = error });
					}
					catch (JsonException)
					{
						return Json(new { success = false, error = $"System error: API returned invalid data. Content: {rawResponse}" });
					}
				}

				return Json(new { success = true, result = "Shop added successfully!" });
			}
			catch (Exception ex)
			{
				return Json(new { success = false, error = $"System error: {ex.Message}" });
			}
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit([FromBody] ShopCRUDDTO shop)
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
				return Json(new { success = false, error = "Please log in to edit the shop!" });
			}

			if (role != 1)
			{
				return Json(new { success = false, error = "You do not have permission to edit the shop!" });
			}

			Console.WriteLine($"Received data: Id={shop.Id}, CategoryId={shop.CategoryId}, Name={shop.Name}, Description={shop.Description}, Weight={shop.Weight}, Dimensions={shop.Dimensions}, Image={shop.Image}, Price={shop.Price}, Quantity={shop.Quantity}, Status={shop.Status}");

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
				var content = new StringContent(JsonSerializer.Serialize(shop), Encoding.UTF8, "application/json");
				var response = await _httpClient.PutAsync($"{_apiUrl}/Shops/Edit", content);

				var rawResponse = await response.Content.ReadAsStringAsync();
				Console.WriteLine($"API response: {rawResponse}");

				if (!response.IsSuccessStatusCode)
				{
					try
					{
						var apiResponse = JsonSerializer.Deserialize<APIResponse<ShopCRUDDTO>>(rawResponse, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
						var error = apiResponse?.Code switch
						{
							"1001" => "Shop not found.",
							"1003" => "Error updating shop.",
							_ => $"Error updating shop. Status code: {response.StatusCode}. Content: {rawResponse}"
						};
						return Json(new { success = false, error = error });
					}
					catch (JsonException)
					{
						return Json(new { success = false, error = $"System error: API returned invalid data. Content: {rawResponse}" });
					}
				}

				return Json(new { success = true, result = "Shop updated successfully!" });
			}
			catch (Exception ex)
			{
				return Json(new { success = false, error = $"System error: {ex.Message}" });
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
				return Json(new { success = false, message = "Please log in to delete the shop!" });
			}

			await RefreshTokenIfNeeded();

			try
			{
				var getResponse = await _httpClient.GetAsync($"{_apiUrl}/Shops/GetById/{id}");
				if (!getResponse.IsSuccessStatusCode)
				{
					return Json(new { success = false, message = $"Shop not found. Status code: {getResponse.StatusCode}" });
				}

				var json = await getResponse.Content.ReadAsStringAsync();
				var apiResponse = JsonSerializer.Deserialize<APIResponse<ShopDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
				if (apiResponse == null || apiResponse.Result == null)
				{
					return Json(new { success = false, message = "Unable to deserialize shop data from API." });
				}

				if (role != 1)
				{
					return Json(new { success = false, message = "You do not have permission to delete the shop!" });
				}

				var response = await _httpClient.DeleteAsync($"{_apiUrl}/Shops/Delete/{id}");
				if (!response.IsSuccessStatusCode)
				{
					var deleteJson = await response.Content.ReadAsStringAsync();
					var deleteApiResponse = string.IsNullOrEmpty(deleteJson)
						? null
						: JsonSerializer.Deserialize<APIResponse<object>>(deleteJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

					var message = deleteApiResponse?.Code switch
					{
						"1001" => "Shop not found.",
						"1003" => "Error deleting shop.",
						_ => $"Error deleting shop. Status code: {response.StatusCode}"
					};
					return Json(new { success = false, message = message ?? "Unknown error deleting shop." });
				}

				return RedirectToAction("ManageShops", "Shop");
            }
			catch (Exception ex)
			{
				return Json(new { success = false, message = $"System error: {ex.Message}" });
			}
		}
	}
}