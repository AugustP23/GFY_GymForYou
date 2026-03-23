using GFY_GymForYou.HttpResponse;
using GFY_GymForYou.Models.DTOs;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace GFY_GymForYou.Controllers
{
	public class CartController : Controller
	{
		private readonly HttpClient _httpClient;
		private readonly string _apiUrl;

		public CartController(HttpClient httpClient, IConfiguration configuration)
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

            if (string.IsNullOrEmpty(token) || tokenExpiry.AddMinutes(5) <= DateTime.Now)
            {
                if (!string.IsNullOrEmpty(refreshToken))
                {
                    var refreshContent = new StringContent(JsonSerializer.Serialize(new { RefreshToken = refreshToken }), Encoding.UTF8, "application/json");
                    var refreshResponse = await _httpClient.PostAsync($"{_apiUrl}/Authentication/RefreshToken", refreshContent);

                    var refreshJson = await refreshResponse.Content.ReadAsStringAsync();
                    Console.WriteLine($"RefreshToken API Response: {refreshJson}"); // Log để debug

                    if (refreshResponse.IsSuccessStatusCode)
                    {
                        var refreshData = JsonSerializer.Deserialize<APIResponse<ApplicationUser>>(refreshJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                        if (refreshData?.Code == "1000" && refreshData.Result != null)
                        {
                            token = refreshData.Result.Token;
                            HttpContext.Session.SetString("JWTToken", token);
                            HttpContext.Session.SetString("RefreshToken", refreshData.Result.RefreshToken);
                            HttpContext.Session.SetString("TokenExpiry", refreshData.Result.RefreshTokenExpiryTime.ToString());
                            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                        }
                        else
                        {
                            Console.WriteLine($"RefreshToken API Error: Code {refreshData?.Code}, Message: ");
                           
                        }
                    }
                    else
                    {
                        Console.WriteLine($"RefreshToken HTTP Error: {refreshResponse.StatusCode}, Response: {refreshJson}");
                        throw new Exception($"Failed to refresh token: HTTP {refreshResponse.StatusCode}");
                    }
                }
                else
                {
                    Console.WriteLine("No refresh token available.");
                    throw new Exception("No refresh token available.");
                }
            }
            else
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }

        private async Task LogoutSession()
        {
            HttpContext.Session.Clear();
            _httpClient.DefaultRequestHeaders.Clear();
            await HttpContext.SignOutAsync();
            // Không chuyển hướng ở đây, để action gọi trả về JSON
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(CartAddDTO cartAddDTO)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return Json(new { success = false, message = "Please log in to add to cart!" });
            }

            var (isAuthenticated, accountId, _) = GetUserInfo();
            Console.WriteLine($"IsAuthenticated: {isAuthenticated}, AccountId: {accountId}, Received AccountId: {cartAddDTO?.AccountId}");

            if (!isAuthenticated)
            {
                return Json(new { success = false, message = "Please log in to add to cart!" });
            }

            if (cartAddDTO == null || cartAddDTO.ShopId <= 0 || cartAddDTO.Quantity <= 0)
            {
                return Json(new { success = false, message = "Invalid cart data!" });
            }

            cartAddDTO.AccountId = accountId;

            await RefreshTokenIfNeeded();

            try
            {
                var content = new StringContent(JsonSerializer.Serialize(cartAddDTO), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{_apiUrl}/Cart/Add", content);

                var rawResponse = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"API Response: {rawResponse}");
                var apiResponse = JsonSerializer.Deserialize<APIResponse<CartDTO>>(rawResponse, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (!response.IsSuccessStatusCode || apiResponse?.Code != "1000")
                {
                    var error = apiResponse?.Code switch
                    {
                        "1001" => "Account or product does not exist.",
                        "1003" => "Invalid input data.",
                        "1004" => "Not enough stock available to add this item to your cart.",
                        _ => $"Error adding to cart. Status code: {response.StatusCode}, Content: {rawResponse}"
                    };

                    // Dừng luôn tại đây, không chạy xuống đoạn success
                    return Json(new { success = false, message = error });
                }


                // Gọi /Cart/GetCartCount để lấy tổng số lượng
                var cartCountResponse = await _httpClient.GetAsync($"{_apiUrl}/Cart/GetCartCount/{accountId}");
                var cartCountJson = await cartCountResponse.Content.ReadAsStringAsync();
                Console.WriteLine($"GetCartCount API Response: {cartCountJson}");

                int cartCount = 0;
                if (cartCountResponse.IsSuccessStatusCode)
                {
                    var cartCountApi = JsonSerializer.Deserialize<APIResponse<int>>(cartCountJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (cartCountApi?.Code == "1000")
                    {
                        cartCount = cartCountApi.Result;
                    }
                    else
                    {
                        Console.WriteLine($"GetCartCount API Error: Code {cartCountApi?.Code}, Message: {cartCountApi}");
                    }
                }
                else
                {
                    Console.WriteLine($"GetCartCount HTTP Error: {cartCountResponse.StatusCode}");
                }

                return Json(new { success = true, message = "Product added to cart!", cartCount });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in AddToCart: {ex.Message}");
                return Json(new { success = false, message = $"System error: {ex.Message}" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCartCount(int? accountId)
        {
            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return Json(new { code = "9998", message = "Not authenticated or missing UserInfo", result = 0 });
            }

            var (isAuthenticated, sessionAccountId, _) = GetUserInfo();
            var targetAccountId = accountId ?? sessionAccountId;

            if (!isAuthenticated || targetAccountId <= 0)
            {
                return Json(new { code = "9998", message = "Not authenticated or missing AccountID", result = 0 });
            }

            await RefreshTokenIfNeeded();

            try
            {
                var response = await _httpClient.GetAsync($"{_apiUrl}/Cart/GetCartCount/{targetAccountId}");
                var json = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"GetCartCount API Response: {json}");

                if (!response.IsSuccessStatusCode)
                {
                    return Json(new { code = "9997", message = $"API error: {response.StatusCode}", result = 0 });
                }

                var apiResponse = JsonSerializer.Deserialize<APIResponse<int>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (apiResponse?.Code != "1000")
                {
                    return Json(new { code = apiResponse.Code });
                }

                return Json(new { code = "1000", message = "Thành công", result = apiResponse.Result });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetCartCount: {ex.Message}");
                return Json(new { code = "9999", message = $"System error: {ex.Message}", result = 0 });
            }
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
                var (isAuthenticated, accountId, _) = GetUserInfo();
                if (!isAuthenticated)
                {
                    //TempData["Message"] = "Please log in to view your cart!";
                    TempData["MessageType"] = "error";
                    return RedirectToAction("Index", "Home");
                }

                await RefreshTokenIfNeeded();

                var response = await _httpClient.GetAsync($"{_apiUrl}/Cart/GetByAccountId/{accountId}");
                if (!response.IsSuccessStatusCode)
                {
                    TempData["Message"] = $"Unable to load cart. Status code: {response.StatusCode}";
                    TempData["MessageType"] = "error";
                    return View("~/Views/Cart/Index.cshtml", new List<CartDTO>());
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<IEnumerable<CartDTO>>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiResponse?.Code != "1000" || apiResponse.Result == null)
                {
                    TempData["Message"] = apiResponse?.Code switch
                    {
                        "1001" => "Cart not found.",
                        "1003" => "Invalid data.",
                        _ => $"API returned an error. Error code: {apiResponse?.Code ?? "Unknown"}"
                    };
                    TempData["MessageType"] = "error";
                    return View("~/Views/Cart/Index.cshtml", apiResponse.Result?.ToList() ?? new List<CartDTO>());
                }

                // Assign AccountId to ViewBag for use in the view
                ViewBag.AccountId = accountId;

                return View("~/Views/Cart/Index.cshtml", apiResponse.Result);

            }
            catch (HttpRequestException ex)
            {
                //TempData["Message"] = "API connection error: " + ex.Message;
                TempData["MessageType"] = "error";
                return View("~/Views/Cart/Index.cshtml", new List<CartDTO>());
            }
            catch (JsonException ex)
            {
                //TempData["Message"] = "System error: Invalid data returned from API. Details: " + ex.Message;
                TempData["MessageType"] = "error";
                return View("~/Views/Cart/Index.cshtml", new List<CartDTO>());
            }
            catch (Exception ex)
            {
                //TempData["Message"] = "System error: " + ex.Message;
                TempData["MessageType"] = "error";
                return View("~/Views/Cart/Index.cshtml", new List<CartDTO>());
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
            var (isAuthenticated, accountId, _) = GetUserInfo();
            if (!isAuthenticated || id <= 0)
                return Json(new { success = false, message = "Unauthorized or invalid request." });

            try
            {
                // Xoá trực tiếp, API sẽ tự kiểm tra quyền nếu cần
                var response = await _httpClient.DeleteAsync($"{_apiUrl}/Cart/Delete/{id}?accountId={accountId}");

                if (!response.IsSuccessStatusCode)
                {
                    var deleteJson = await response.Content.ReadAsStringAsync();
                    var deleteApiResponse = string.IsNullOrEmpty(deleteJson)
                        ? null
                        : JsonSerializer.Deserialize<APIResponse<object>>(deleteJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    var message = deleteApiResponse?.Code switch
                    {
                        "1001" => "Cart item not found.",
                        "1003" => "Invalid data.",
                        _ => $"Error deleting cart item. Status code: {response.StatusCode}"
                    };
                    return Json(new { success = false, message });
                }

                return Json(new { success = true, message = "Cart item deleted successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuantity([FromForm] CartUpdateDTO cartUpdateDTO)
        {
            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                Console.WriteLine("Missing JWTToken or UserInfo in session.");
                return Json(new { success = false, message = "Please log in to update the cart!" });
            }

            var (isAuthenticated, accountId, _) = GetUserInfo();
            if (!isAuthenticated)
            {
                Console.WriteLine("User not authenticated.");
                return Json(new { success = false, message = "Please log in to update the cart!" });
            }

            if (cartUpdateDTO == null || cartUpdateDTO.Id <= 0 || cartUpdateDTO.Quantity <= 0)
            {
                Console.WriteLine($"Invalid CartUpdateDTO: Id={cartUpdateDTO?.Id}, Quantity={cartUpdateDTO?.Quantity}");
                return Json(new { success = false, message = "Invalid data!" });
            }

            cartUpdateDTO.AccountId = accountId;

            try
            {
                await RefreshTokenIfNeeded();

                var content = new StringContent(JsonSerializer.Serialize(cartUpdateDTO), Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"{_apiUrl}/Cart/UpdateQuantity", content);

                var rawResponse = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"UpdateQuantity API Response: {rawResponse}");

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"UpdateQuantity HTTP Error: {response.StatusCode}");
                    return Json(new { success = false, message = $"API error: {response.StatusCode}" });
                }

                var apiResponse = JsonSerializer.Deserialize<APIResponse<CartDTO>>(rawResponse, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiResponse?.Code != "1000")
                {
                    var message = apiResponse?.Code switch
                    {
                        "1001" => "Cart item not found.",
                        "1003" => "Invalid data.",
                        "1004" => "You do not have permission to update this item.",
                        _ => $"Error updating quantity. Code: {apiResponse?.Code}"
                    };
                    Console.WriteLine($"UpdateQuantity API Error: {message}");
                    return Json(new { success = false, message });
                }

                // Lấy giỏ hàng để tính tổng tiền
                var cartResponse = await _httpClient.GetAsync($"{_apiUrl}/Cart/GetByAccountId/{cartUpdateDTO.AccountId}");
                var cartJson = await cartResponse.Content.ReadAsStringAsync();
                Console.WriteLine($"GetCartItems API Response: {cartJson}");

                if (!cartResponse.IsSuccessStatusCode)
                {
                    Console.WriteLine($"GetCartItems HTTP Error: {cartResponse.StatusCode}");
                    return Json(new { success = false, message = $"Error fetching cart: {cartResponse.StatusCode}" });
                }

                var cartApiResponse = JsonSerializer.Deserialize<APIResponse<IEnumerable<CartDTO>>>(cartJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                decimal total = 0;
                if (cartApiResponse?.Code == "1000" && cartApiResponse.Result != null)
                {
                    total = cartApiResponse.Result.Sum(item => item.Price * item.Quantity);
                }
                else
                {
                    Console.WriteLine($"GetCartItems API Error: Code {cartApiResponse?.Code}, Message: {cartApiResponse}");
                    return Json(new { success = false, message = "Error fetching cart total." });
                }

                return Json(new
                {
                    success = true,
                    message = "Quantity updated successfully!",
                    cartItem = apiResponse.Result,
                    total = total
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in UpdateQuantity: {ex.Message}");
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        

    }
}