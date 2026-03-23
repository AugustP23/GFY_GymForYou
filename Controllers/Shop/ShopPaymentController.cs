using GFY_GymForYou.Models.DTOs;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static GFY_GymForYou.Models.DTOs.PaymentShopDTO;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text;
using System.Globalization;

namespace GFY_GymForYou.Controllers.Shop
{
    public class ShopPaymentController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ShopPaymentController> _logger;

        public ShopPaymentController(HttpClient httpClient, IConfiguration configuration, ILogger<ShopPaymentController> logger)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _apiUrl = configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5214/apigateway";
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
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
            Console.WriteLine($"[DEBUG {DateTime.Now}] GetUserInfo - AccountId: {accountId}, Role: {role}, IsAuthenticated: {isAuthenticated}");
            System.IO.File.AppendAllText("shop_payment_debug.log", $"[DEBUG {DateTime.Now}] GetUserInfo - AccountId: {accountId}, Role: {role}, IsAuthenticated: {isAuthenticated}\n");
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
                        }
                        else
                        {
                            await LogoutSession();
                        }
                    }
                    else
                    {
                        await LogoutSession();
                    }
                }
                else
                {
                    await LogoutSession();
                }
            }
            else
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }

        private async Task LogoutSession()
        {
            HttpContext.Response.Clear();
            HttpContext.Session.Clear();
            _httpClient.DefaultRequestHeaders.Clear();
            await HttpContext.SignOutAsync();
        }

        public async Task<IActionResult> Checkout(string accountId = null, string totalPrice = null, string description = null, string orderCode = null, string cartItems = null)
        {
            var (isAuthenticated, currentAccountId, _) = GetUserInfo();
            if (!isAuthenticated)
            {
                var returnUrl = Url.Action("Checkout", "ShopPayment", new { accountId, totalPrice, description, orderCode, cartItems });
                return RedirectToAction("Login", "Authentication", new { returnUrl });
            }

            await RefreshTokenIfNeeded();

            try
            {
                int parsedAccountId = accountId != null ? int.Parse(accountId) : currentAccountId;
                Console.WriteLine($"[DEBUG {DateTime.Now}] Input accountId: {accountId}, CurrentAccountId: {currentAccountId}, Parsed AccountId: {parsedAccountId}");
                System.IO.File.AppendAllText("shop_payment_debug.log", $"[DEBUG {DateTime.Now}] Input accountId: {accountId}, CurrentAccountId: {currentAccountId}, Parsed AccountId: {parsedAccountId}\n");
                _logger.LogInformation("Input accountId: {InputAccountId}, CurrentAccountId: {CurrentAccountId}, Parsed AccountId: {ParsedAccountId}", accountId, currentAccountId, parsedAccountId);

                decimal parsedTotalPrice = totalPrice != null ? decimal.Parse(totalPrice.Replace(" VND", "").Replace(",", "")) : 0m;
                string parsedDescription = description ?? "Thanh toán từ giỏ hàng";
                int parsedOrderCode = orderCode != null ? int.Parse(orderCode) : ((int)(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() % 1000000) + new Random().Next(1000, 9999));

                List<CartDTO> cartItemsList = new List<CartDTO>();
                if (!string.IsNullOrEmpty(cartItems))
                {
                    cartItemsList = JsonSerializer.Deserialize<List<CartDTO>>(cartItems, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<CartDTO>();
                    if (cartItemsList.Any())
                    {
                        parsedTotalPrice = cartItemsList.Sum(item => item.Price * item.Quantity);
                        parsedDescription = string.Join(", ", cartItemsList.Select(item => item.Name));
                    }
                }
                else
                {
                    var response = await _httpClient.GetAsync($"{_apiUrl}/Cart/GetByAccountId/{parsedAccountId}");
                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        Console.WriteLine($"[DEBUG {DateTime.Now}] API Response JSON for AccountId {parsedAccountId}: {json}");
                        System.IO.File.AppendAllText("shop_payment_debug.log", $"[DEBUG {DateTime.Now}] API Response JSON for AccountId {parsedAccountId}: {json}\n");
                        _logger.LogInformation("API Response Content for AccountId {AccountId}: {Json}", parsedAccountId, json);
                        try
                        {
                            if (!string.IsNullOrEmpty(json) && !json.Trim().EndsWith("}"))
                            {
                                json += "}";
                                Console.WriteLine($"[DEBUG {DateTime.Now}] Attempting to fix invalid JSON for AccountId {parsedAccountId}: {json}");
                                System.IO.File.AppendAllText("shop_payment_debug.log", $"[DEBUG {DateTime.Now}] Attempting to fix invalid JSON for AccountId {parsedAccountId}: {json}\n");
                                _logger.LogWarning("Attempting to fix invalid JSON for AccountId {AccountId}: {Json}", parsedAccountId, json);
                            }
                            var apiResponse = JsonSerializer.Deserialize<APIResponse<IEnumerable<CartDTO>>>(json, new JsonSerializerOptions
                            {
                                PropertyNameCaseInsensitive = true,
                                AllowTrailingCommas = true
                            });
                            if (apiResponse?.Code == "1000" && apiResponse.Result != null)
                            {
                                cartItemsList = apiResponse.Result.ToList();
                                if (cartItemsList.Any())
                                {
                                    parsedTotalPrice = cartItemsList.Sum(item => item.Price * item.Quantity);
                                    parsedDescription = string.Join(", ", cartItemsList.Select(item => item.Name));
                                }
                            }
                            else
                            {
                                _logger.LogWarning("Invalid API response for AccountId {AccountId}: Code={Code}, Result={Result}", parsedAccountId, apiResponse?.Code, apiResponse?.Result);
                                ViewBag.ErrorMessage = apiResponse?.Code == "1003" ? "No shopping cart found for this account." : "Data from the shopping cart API is invalid.";
                            }
                        }
                        catch (JsonException ex)
                        {
                            Console.WriteLine($"[ERROR {DateTime.Now}] Failed to deserialize JSON for AccountId {parsedAccountId}: {json}");
                            System.IO.File.AppendAllText("shop_payment_debug.log", $"[ERROR {DateTime.Now}] Failed to deserialize JSON for AccountId {parsedAccountId}: {json}\n");
                            _logger.LogError(ex, "Failed to deserialize JSON for AccountId {AccountId}: Raw JSON={Json}", parsedAccountId, json);
                            ViewBag.ErrorMessage = "Error parsing data from shopping cart API. Please check log.";
                        }
                    }
                    else
                    {
                        _logger.LogError("API call failed for AccountId {AccountId} with status: {StatusCode}", parsedAccountId, response.StatusCode);
                        ViewBag.ErrorMessage = "Unable to connect to the shopping cart API.";
                    }
                }

                if (parsedTotalPrice == 0)
                {
                    ViewBag.ErrorMessage = "Cart is empty.";
                    return View("~/Views/ShopPayment/Checkout.cshtml", new List<CartDTO>());
                }

                var cancelUrl = _configuration["PaymentShopSettings:CancelUrl"];
                var returnUrl = _configuration["PaymentShopSettings:ReturnUrl"];
                if (string.IsNullOrEmpty(cancelUrl) || string.IsNullOrEmpty(returnUrl))
                {
                    _logger.LogWarning("PaymentShopSettings are not configured correctly: CancelUrl={CancelUrl}, ReturnUrl={ReturnUrl}", cancelUrl, returnUrl);
                    ViewBag.ErrorMessage = "Invalid payment configuration.";
                    return View("~/Views/ShopPayment/Checkout.cshtml", cartItemsList);
                }

                ViewBag.OrderCode = parsedOrderCode.ToString();
                ViewBag.TotalPrice = parsedTotalPrice;
                ViewBag.Description = parsedDescription;
                ViewBag.CancelUrl = cancelUrl;
                ViewBag.ReturnUrl = returnUrl;
                ViewBag.AccountId = parsedAccountId;

                return View("~/Views/ShopPayment/Checkout.cshtml", cartItemsList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Checkout for AccountId: {AccountId}", accountId ?? currentAccountId.ToString());
                ViewBag.ErrorMessage = $"System error: {ex.Message}";
                return View("~/Views/ShopPayment/Checkout.cshtml", new List<CartDTO>());
            }
        }

        // POST: ShopPayment/CreatePayment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePayment()
        {
            var (isAuthenticated, accountId, role) = GetUserInfo();
            if (!isAuthenticated)
            {
                return Json(new { success = false, message = "Please login to checkout!" });
            }

            await RefreshTokenIfNeeded();

            try
            {
                if (accountId <= 0)
                {
                    _logger.LogWarning("AccountId is null or invalid: {AccountId}", accountId);
                    return Json(new { success = false, message = "Invalid account. Please log in again." });
                }

                var orderCode = Request.Form["OrderCode"].FirstOrDefault();
                var totalPriceStr = Request.Form["Price"].FirstOrDefault();
                decimal totalPrice = 0m;
                if (string.IsNullOrEmpty(totalPriceStr) || !decimal.TryParse(totalPriceStr, NumberStyles.Any, CultureInfo.InvariantCulture, out totalPrice) || totalPrice < 10000)
                {
                    _logger.LogWarning("Invalid TotalPrice: Raw value={RawValue}, Parsed value={ParsedValue}", totalPriceStr, totalPrice);
                    return Json(new { success = false, message = "Invalid amount. Minimum amount is 10,000 VND." });
                }
                var description = Request.Form["Description"].FirstOrDefault();
                var cancelUrl = Request.Form["CancelUrl"].FirstOrDefault();
                var returnUrl = Request.Form["ReturnUrl"].FirstOrDefault();

                if (string.IsNullOrEmpty(orderCode) || string.IsNullOrEmpty(description) || string.IsNullOrEmpty(cancelUrl) || string.IsNullOrEmpty(returnUrl))
                {
                    _logger.LogWarning("Invalid payment data: OrderCode={OrderCode}, Description={Description}", orderCode, description);
                    return Json(new { success = false, message = "Invalid payment data." });
                }

                var cartResponse = await _httpClient.GetAsync($"{_apiUrl}/Cart/GetByAccountId/{accountId}");
                string status = "Shop Payment";
                string name = "Unknown Product";
                int itemCount = 1;
                if (cartResponse.IsSuccessStatusCode)
                {
                    var cartJson = await cartResponse.Content.ReadAsStringAsync();
                    var apiResponse = JsonSerializer.Deserialize<APIResponse<IEnumerable<CartDTO>>>(cartJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (apiResponse?.Code == "1000" && apiResponse.Result != null)
                    {
                        var cartItems = apiResponse.Result.ToList();
                        itemCount = cartItems.Sum(item => item.Quantity);
                        status = string.Join(", ", cartItems.Select(item => item.Name).Distinct());
                        name = cartItems.Any() ? cartItems.First().Name : "Unknown Product";
                    }
                }

                string newDescription = itemCount.ToString();

                var requestData = new
                {
                    AccountId = accountId,
                    Name = name, // Thêm Name
                    Price = totalPrice,
                    Description = "Number of products: " + newDescription,
                    CancelUrl = cancelUrl,
                    ReturnUrl = returnUrl,
                    Status = status,
                    OrderCode = orderCode,
                    StatusPayment = "Pending"
                };

                var jsonContent = JsonSerializer.Serialize(requestData);
                _logger.LogInformation("Request to {ApiUrl}/ShopPayments/checkout: {JsonContent}", _apiUrl, jsonContent);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{_apiUrl}/ShopPayments/checkout", content);

                var responseContent = await response.Content.ReadAsStringAsync();
                _logger.LogInformation("API Response Content: {ResponseContent}", responseContent);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("API Error: {ResponseContent}", responseContent);
                    var apiResponse = JsonSerializer.Deserialize<APIResponse<ShopPaymentDTO>>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    var message = apiResponse?.Code switch
                    {
                        "1001" => "Tài khoản không tồn tại.",
                        "1003" => $"Lỗi hệ thống từ Payment Service. Chi tiết: {responseContent}",
                        "1004" => "Số tiền không hợp lệ. Số tiền tối thiểu là 10,000 VND.",
                        _ => $"Không thể kết nối Payment Service. Mã trạng thái: {response.StatusCode}. Chi tiết: {responseContent}"
                    };
                    return Json(new { success = false, message = message });
                }

                var paymentResponse = JsonSerializer.Deserialize<APIResponse<ShopPaymentDTO>>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (paymentResponse == null || paymentResponse.Code != "1000" || paymentResponse.Result == null)
                {
                    _logger.LogError("Failed to deserialize API response or invalid response code.");
                    return Json(new { success = false, message = "Invalid payment data from Payment Service." });
                }

                if (string.IsNullOrEmpty(paymentResponse.Result.OrderCode) || string.IsNullOrEmpty(paymentResponse.Result.CheckoutUrl))
                {
                    _logger.LogError("API Response contains invalid data: OrderCode={OrderCode}, CheckoutUrl={CheckoutUrl}",
                        paymentResponse.Result.OrderCode ?? "null", paymentResponse.Result.CheckoutUrl ?? "null");
                    return Json(new { success = false, message = "Invalid payment data from Payment Service." });
                }

                return Json(new { success = true, checkoutUrl = paymentResponse.Result.CheckoutUrl, orderCode = paymentResponse.Result.OrderCode });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception in CreatePayment");
                return Json(new { success = false, message = "System error: " + ex.Message });
            }
        }



        // GET: ShopPayment/Success
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Success(string orderCode, string status, string paymentLinkId, string code, string id, bool cancel)
        {
            Console.WriteLine($"[DEBUG {DateTime.Now}] Received callback from PayOS: orderCode={orderCode}, status={status}, paymentLinkId={paymentLinkId}, code={code}, id={id}, cancel={cancel}");
            System.IO.File.AppendAllText("shop_payment_debug.log", $"[DEBUG {DateTime.Now}] Received callback from PayOS: orderCode={orderCode}, status={status}, paymentLinkId={paymentLinkId}, code={code}, id={id}, cancel={cancel}\n");

            if (string.IsNullOrEmpty(orderCode) || string.IsNullOrEmpty(status))
            {
                Console.WriteLine("[WARNING] Missing orderCode or status in callback from PayOS");
                ViewBag.ErrorMessage = "Invalid payment information.";
                return View("~/Views/ShopPayment/Success.cshtml", new ShopPaymentDTO { OrderCode = orderCode, StatusPayment = "Unknown" });
            }

            if (HttpContext.Session.GetString($"Processed_{orderCode}") == "true")
            {
                Console.WriteLine($"[WARNING] Order {orderCode} already processed");
                ViewBag.SuccessMessage = "Payment has been processed previously.";
                return View("~/Views/ShopPayment/Success.cshtml", new ShopPaymentDTO { OrderCode = orderCode, StatusPayment = "PAID" });
            }

            var successResponse = await _httpClient.GetAsync($"{_apiUrl}/ShopPayments/success?orderCode={orderCode}&status={status}");
            var successResponseContent = await successResponse.Content.ReadAsStringAsync();
            Console.WriteLine($"[DEBUG {DateTime.Now}] Success API Response: {successResponseContent}");
            System.IO.File.AppendAllText("shop_payment_debug.log", $"[DEBUG {DateTime.Now}] Success API Response: {successResponseContent}\n");

            if (!successResponse.IsSuccessStatusCode)
            {
                Console.WriteLine($"[ERROR] API Error in Success: {successResponseContent}");
                ViewBag.ErrorMessage = $"There was an error processing payment. Details: {successResponseContent}";
                return View("~/Views/ShopPayment/Success.cshtml", new ShopPaymentDTO { OrderCode = orderCode, StatusPayment = "Unknown" });
            }

            var successPaymentResponse = JsonSerializer.Deserialize<APIResponse<ShopPaymentDTO>>(successResponseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (successPaymentResponse == null || successPaymentResponse.Result == null)
            {
                Console.WriteLine($"[WARNING] Invalid API response for success: {successResponseContent}");
                ViewBag.ErrorMessage = "System error while processing payment.";
                return View("~/Views/ShopPayment/Success.cshtml", new ShopPaymentDTO { OrderCode = orderCode, StatusPayment = "Unknown" });
            }

            var payment = successPaymentResponse.Result;
            payment.StatusPayment = status == "PAID" ? "PAID" : "Unknown";
            payment.Status = "Active";

            HttpContext.Session.SetString($"Processed_{orderCode}", "true");

            if (status == "PAID")
            {
                ViewBag.SuccessMessage = "Payment successful!";
                // Lấy AccountId từ payment hoặc session
                int accountId = payment.AccountId; // Giả sử AccountId được trả về trong ShopPaymentDTO
                var clearCartResponse = await _httpClient.GetAsync($"{_apiUrl}/ShopPayments/clear-cart?accountId={accountId}");
                var clearCartContent = await clearCartResponse.Content.ReadAsStringAsync();
                Console.WriteLine($"[DEBUG {DateTime.Now}] Clear Cart Response: {clearCartContent}");
            }
            else
            {
                ViewBag.ErrorMessage = "Payment failed.";
            }

            return View("~/Views/ShopPayment/Success.cshtml", payment);
        }

        // GET: ShopPayment/Cancel
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Cancel(string orderCode, string status, string paymentLinkId, string code, string id, bool cancel)
        {
            _logger.LogInformation("Received callback from PayOS (Cancel): orderCode={OrderCode}, status={Status}, paymentLinkId={PaymentLinkId}, code={Code}, id={Id}, cancel={Cancel}",
                orderCode, status, paymentLinkId, code, id, cancel);

            try
            {
                if (string.IsNullOrEmpty(orderCode) || string.IsNullOrEmpty(status))
                {
                    _logger.LogWarning("Missing orderCode or status in callback from PayOS");
                    return RedirectToAction("Error", "Home", new { message = "Invalid payment information." });
                }

                var response = await _httpClient.GetAsync($"{_apiUrl}/ShopPayment/cancel?orderCode={orderCode}&status={status}");
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("API Error in Cancel: {ErrorContent}", errorContent);
                    return RedirectToAction("Error", "Home", new { message = $"Cancel payment failed: {errorContent}" });
                }

                var responseJson = await response.Content.ReadAsStringAsync();
                var paymentResponse = JsonSerializer.Deserialize<APIResponse<ShopPaymentDTO>>(responseJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (paymentResponse?.Code != "1000" || paymentResponse.Result == null)
                {
                    _logger.LogWarning("Cancel failed for orderCode: {OrderCode}, Code: {Code}", orderCode, paymentResponse?.Code ?? "Unknown");
                    return RedirectToAction("Error", "Home", new { message = $"Payment cancellation failed. Error code: {paymentResponse?.Code}" });
                }

                return View("~/Views/ShopPayment/Cancel.cshtml", paymentResponse.Result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception in Cancel for orderCode: {OrderCode}", orderCode);
                return RedirectToAction("Error", "Home", new { message = $"System error: {ex.Message}" });
            }
        }

        // GET: ShopPayment/HistoryPayment
        [HttpGet]
        public async Task<IActionResult> HistoryPayment()
        {
            var (isAuthenticated, accountId, _) = GetUserInfo();
            if (!isAuthenticated)
            {
                var returnUrl = Url.Action("HistoryPayment", "ShopPayment");
                return RedirectToAction("Login", "Authentication", new { returnUrl });
            }

            await RefreshTokenIfNeeded();

            try
            {
                _logger.LogInformation("Fetching payment history for AccountID: {AccountId}", accountId);
                var response = await _httpClient.GetAsync($"{_apiUrl}/ShopPayments/GetByAccountId?accountId={accountId}");
                var responseContent = await response.Content.ReadAsStringAsync();
                _logger.LogInformation("API Response Content: {ResponseContent}", responseContent);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("API Error: {ResponseContent}", responseContent);
                    ViewBag.ErrorMessage = "Unable to retrieve payment history. Please try again later.";
                    return View("~/Views/ShopPayment/HistoryPayment.cshtml", new List<ShopPaymentDTO>());
                }

                var paymentResponse = JsonSerializer.Deserialize<APIResponse<List<ShopPaymentDTO>>>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (paymentResponse == null || paymentResponse.Code != "1000" || paymentResponse.Result == null)
                {
                    _logger.LogWarning("Invalid API response: {ResponseContent}", responseContent);
                    ViewBag.ErrorMessage = "No payment history data available.";
                    return View("~/Views/ShopPayment/HistoryPayment.cshtml", new List<ShopPaymentDTO>());
                }

                return View("~/Views/ShopPayment/HistoryPayment.cshtml", paymentResponse.Result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in HistoryPayment for AccountID: {AccountId}", accountId);
                ViewBag.ErrorMessage = "System error. Please try again later.";
                return View("~/Views/ShopPayment/HistoryPayment.cshtml", new List<ShopPaymentDTO>());
            }
        }

        // GET: ShopPayment/ManagePayment
        [HttpGet]
        [Authorize] // Yêu cầu đăng nhập
        public async Task<IActionResult> ManagePayment()
        {
            var (isAuthenticated, accountId, role) = GetUserInfo();
            if (!isAuthenticated)
            {
                var returnUrl = Url.Action("ManagePayment", "ShopPayment");
                return RedirectToAction("Login", "Authentication", new { returnUrl });
            }

            // Kiểm tra vai trò admin (giả định Role = 1 là admin)
            if (role != 1)
            {
                _logger.LogWarning("Unauthorized access to ManagePayment by AccountID: {AccountId}, Role: {Role}", accountId, role);
                return RedirectToAction("Error", "Home", new { message = "You do not have permission to access this page." });
            }

            await RefreshTokenIfNeeded();

            try
            {
                _logger.LogInformation("Fetching all payment history for admin (AccountID: {AccountId})", accountId);
                var response = await _httpClient.GetAsync($"{_apiUrl}/ShopPayments/GetAllPayments");
                var responseContent = await response.Content.ReadAsStringAsync();
                _logger.LogInformation("API Response Content: {ResponseContent}", responseContent);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("API Error: {ResponseContent}", responseContent);
                    ViewBag.ErrorMessage = "Unable to retrieve payment history data. Please try again later.";
                    return View("~/Views/ShopPayment/ManagePayment.cshtml", new List<ShopPaymentDTO>());
                }

                var paymentResponse = JsonSerializer.Deserialize<APIResponse<List<ShopPaymentDTO>>>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (paymentResponse == null || paymentResponse.Code != "1000" || paymentResponse.Result == null)
                {
                    _logger.LogWarning("Invalid API response: {ResponseContent}", responseContent);
                    ViewBag.ErrorMessage = "No payment history data available.";
                    return View("~/Views/ShopPayment/ManagePayment.cshtml", new List<ShopPaymentDTO>());
                }

                return View("~/Views/ShopPayment/ManagePayment.cshtml", paymentResponse.Result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in ManagePayment for admin (AccountID: {AccountId})", accountId);
                ViewBag.ErrorMessage = "System error. Please try again later.";
                return View("~/Views/ShopPayment/ManagePayment.cshtml", new List<ShopPaymentDTO>());
            }
        }
    }
}