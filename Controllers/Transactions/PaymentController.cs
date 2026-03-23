using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text;
using GFY_GymForYou.Models.DTOs;
using Microsoft.AspNetCore.Authentication;
using static GFY_GymForYou.Models.DTOs.PaymentDTO;
using System.Net.Http.Headers;
using GFY_GymForYou.HttpResponse;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authorization;

namespace GFY_GymForYou.Controllers.Transactions
{
    public class PaymentController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl;
        private readonly IConfiguration _configuration;
        private readonly ILogger<PaymentController> _logger;

        public PaymentController(HttpClient httpClient, IConfiguration configuration, ILogger<PaymentController> logger)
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

        // GET: Payment/Checkout
        public async Task<IActionResult> Checkout(int vipPackageId, decimal price = 0)
        {
            var (isAuthenticated, accountBOMId, _) = GetUserInfo();
            if (!isAuthenticated)
            {
                var returnUrl = Url.Action("Checkout", "Payment", new { vipPackageId, price });
                return RedirectToAction("Login", "Authentication", new { returnUrl });
            }

            await RefreshTokenIfNeeded();

            try
            {
                // Gọi API để lấy thông tin chi tiết của gói VIP
                var response = await _httpClient.GetAsync($"{_apiUrl}/VipPackages/GetById/{vipPackageId}");
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Failed to fetch VIP package details for vipPackageId: {vipPackageId}. Status: {StatusCode}", vipPackageId, response.StatusCode);
                    ViewBag.ErrorMessage = "Unable to load VIP package information.";
                    return View("~/Views/Payment/Checkout.cshtml");
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<VipPackageDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiResponse?.Code != "1000" || apiResponse.Result == null)
                {
                    _logger.LogWarning("Invalid API response for vipPackageId: {vipPackageId}. Code: {Code}", vipPackageId, apiResponse?.Code);
                    ViewBag.ErrorMessage = "VIP package information not found.";
                    return View("~/Views/Payment/Checkout.cshtml");
                }

                var vipPackage = apiResponse.Result;
                // Truyền các thông tin cần thiết qua ViewBag
                ViewBag.Name = vipPackage.Name;
                ViewBag.DurationDays = vipPackage.DurationDays;
                ViewBag.Description = vipPackage.Description;
                ViewBag.Price = price > 0 ? price : vipPackage.Price; // Sử dụng price từ tham số nếu có, nếu không dùng từ API
                ViewBag.VipPackageId = vipPackageId;
                ViewBag.AccountId = accountBOMId;

                return View("~/Views/Payment/Checkout.cshtml");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Checkout for vipPackageId: {vipPackageId}", vipPackageId);
                ViewBag.ErrorMessage = $"System error: {ex.Message}";
                return View("~/Views/Payment/Checkout.cshtml");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePayment([FromBody] PaymentRequestDTO request)
        {
            var (isAuthenticated, accountBOMId, role) = GetUserInfo();
            if (!isAuthenticated)
            {
                return Json(new { success = false, message = "Please login to checkout!" });
            }

            await RefreshTokenIfNeeded();

            try
            {
                if (accountBOMId <= 0)
                {
                    _logger.LogWarning("AccountId is null or invalid: {AccountId}", accountBOMId);
                    return Json(new { success = false, message = "Invalid account. Please log in again." });
                }

                if (request.VipPackageId <= 0)
                {
                    _logger.LogWarning("Invalid vipPackageId: {vipPackageId}", request.VipPackageId);
                    return Json(new { success = false, message = "VIP package is invalid." });
                }
                if (request.Price < 10000)
                {
                    _logger.LogWarning("Invalid price: {Price}. Minimum is 10,000 VND", request.Price);
                    return Json(new { success = false, message = "Invalid amount. Minimum amount is 10,000 VND." });
                }

                // Kiểm tra trạng thái gói VIP hiện tại của tài khoản
                var checkSubscriptionResponse = await _httpClient.GetAsync($"{_apiUrl}/Payments/GetByAccountId?accountId={accountBOMId}");
                if (checkSubscriptionResponse.IsSuccessStatusCode)
                {
                    var checkJson = await checkSubscriptionResponse.Content.ReadAsStringAsync();
                    var checkResponse = JsonSerializer.Deserialize<APIResponse<List<AccountVipSubscriptionDTO>>>(checkJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (checkResponse?.Code == "1000" && checkResponse.Result != null && checkResponse.Result.Any())
                    {
                        var activeSubscription = checkResponse.Result.FirstOrDefault(s => s.Status == "Active");
                        if (activeSubscription != null)
                        {
                            return Json(new { success = false, message = "You already have an active VIP package!", stayOnPage = true });
                        }
                    }
                }

                var cancelUrl = _configuration["PaymentSettings:CancelUrl"];
                var returnUrl = _configuration["PaymentSettings:ReturnUrl"];

                if (string.IsNullOrEmpty(cancelUrl) || string.IsNullOrEmpty(returnUrl))
                {
                    _logger.LogWarning("PaymentSettings are not configured correctly: CancelUrl={CancelUrl}, ReturnUrl={ReturnUrl}", cancelUrl, returnUrl);
                    return Json(new { success = false, message = "Invalid payment configuration." });
                }

                _logger.LogInformation("Using CancelUrl: {CancelUrl}, ReturnUrl: {ReturnUrl}", cancelUrl, returnUrl);

                int orderCode = (int)(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() % 1000000) + new Random().Next(1000, 9999);

                var requestData = new
                {
                    AccountID = accountBOMId,
                    PackageID = request.VipPackageId,
                    Price = request.Price,
                    Description = $"VIP ID Package Payment: {request.VipPackageId}",
                    CancelUrl = cancelUrl,
                    ReturnUrl = returnUrl,
                    Status = "0",
                    OrderCode = orderCode.ToString(),
                    StatusPayment = "Pending"
                };

                var jsonContent = JsonSerializer.Serialize(requestData);
                _logger.LogInformation("Request to {ApiUrl}/Payments/checkout: {JsonContent}", _apiUrl, jsonContent);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{_apiUrl}/Payments/checkout", content);

                var responseContent = await response.Content.ReadAsStringAsync();
                _logger.LogInformation("API Response Content: {ResponseContent}", responseContent);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("API Error: {ResponseContent}", responseContent);
                    var apiResponse = JsonSerializer.Deserialize<APIResponse<AccountVipSubscriptionDTO>>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    var message = apiResponse?.Code switch
                    {
                        "1001" => "Tài khoản không tồn tại.",
                        "1003" => $"Lỗi hệ thống từ Payment Service. Chi tiết: {responseContent}",
                        "1004" => "Số tiền không hợp lệ. Số tiền tối thiểu là 10,000 VND.",
                        _ => $"Không thể kết nối Payment Service. Mã trạng thái: {response.StatusCode}. Chi tiết: {responseContent}"
                    };
                    return Json(new { success = false, message = message });
                }

                var paymentResponse = JsonSerializer.Deserialize<APIResponse<AccountVipSubscriptionDTO>>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (paymentResponse == null)
                {
                    _logger.LogError("Failed to deserialize API response.");
                    return Json(new { success = false, message = "Lỗi hệ thống: Không thể phân tích dữ liệu từ Payment Service." });
                }

                if (paymentResponse.Code != "1000" || paymentResponse.Result == null)
                {
                    var message = paymentResponse.Code switch
                    {
                        "1001" => "Tài khoản không tồn tại.",
                        "1003" => $"Lỗi hệ thống từ Payment Service. Chi tiết: {responseContent}",
                        "1004" => "Số tiền không hợp lệ. Số tiền tối thiểu là 10,000 VND.",
                        _ => $"API trả về lỗi. Mã lỗi: {paymentResponse.Code ?? "Không xác định"}. Chi tiết: {responseContent}"
                    };
                    return Json(new { success = false, message = message });
                }

                if (paymentResponse.Result == null || string.IsNullOrEmpty(paymentResponse.Result.OrderCode) || string.IsNullOrEmpty(paymentResponse.Result.CheckoutUrl))
                {
                    _logger.LogError("API Response contains invalid data: Result={Result}, OrderCode={OrderCode}, CheckoutUrl={CheckoutUrl}",
                        paymentResponse.Result == null ? "null" : paymentResponse.Result.ToString(),
                        paymentResponse.Result?.OrderCode ?? "null",
                        paymentResponse.Result?.CheckoutUrl ?? "null");
                    return Json(new { success = false, message = "Dữ liệu thanh toán không hợp lệ từ Payment Service." });
                }

                return Json(new { success = true, checkoutUrl = paymentResponse.Result.CheckoutUrl, orderCode = paymentResponse.Result.OrderCode });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception in CreatePayment");
                return Json(new { success = false, message = "System error: " + ex.Message });
            }
        }


        // GET: Payment/Success
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Success(string orderCode, string status, string paymentLinkId, string code, string id, bool cancel)
        {
            _logger.LogInformation("Received callback from PayOS: orderCode={OrderCode}, status={Status}, paymentLinkId={PaymentLinkId}, code={Code}, id={Id}, cancel={Cancel}",
                orderCode, status, paymentLinkId, code, id, cancel);

            try
            {
                if (string.IsNullOrEmpty(orderCode) || string.IsNullOrEmpty(status))
                {
                    _logger.LogWarning("Missing orderCode or status in callback from PayOS");
                    ViewBag.ErrorMessage = "Invalid payment information.";
                    return View("Success", new AccountVipSubscriptionDTO { OrderCode = orderCode, StatusPayment = "Unknown" });
                }

                // Khởi tạo Model với dữ liệu ban đầu từ checkout
                AccountVipSubscriptionDTO subscription = new AccountVipSubscriptionDTO
                {
                    OrderCode = orderCode,
                    StatusPayment = "Unknown",
                    AccountID = 174100, // Lấy từ Session hoặc request ban đầu
                    PackageID = 2,      // Lấy từ checkout
                    Price = 10000m,     // Lấy từ checkout
                    StartDate = DateTime.Now, // Giả định từ thời điểm thanh toán
                    Status = "Pending"
                };

                // Gọi API để cập nhật trạng thái thanh toán
                var successResponse = await _httpClient.GetAsync($"{_apiUrl}/Payments/success?orderCode={orderCode}&status={status}");
                var successResponseContent = await successResponse.Content.ReadAsStringAsync();
                _logger.LogInformation("Success API Response: {ResponseContent}", successResponseContent);

                if (successResponse.IsSuccessStatusCode)
                {
                    var successPaymentResponse = JsonSerializer.Deserialize<APIResponse<object>>(successResponseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (successPaymentResponse?.Code == "1000" && successPaymentResponse.Result != null)
                    {
                        if (successPaymentResponse.Result is JsonElement resultElement && resultElement.TryGetProperty("success", out var successElement) && successElement.GetBoolean())
                        {
                            _logger.LogInformation("Payment successful for orderCode: {OrderCode}", orderCode);
                            ViewBag.SuccessMessage = "Payment successful!";
                            subscription.StatusPayment = "PAID";
                            subscription.Status = "Active";
                            subscription.EndDate = DateTime.Now.AddDays(60); // Dựa trên DurationDays (giả định 60 ngày)

                            // Thử lấy lại subscription từ API
                            var updatedResponse = await _httpClient.GetAsync($"{_apiUrl}/Payments?orderCode={orderCode}");
                            if (updatedResponse.IsSuccessStatusCode)
                            {
                                var updatedResponseContent = await updatedResponse.Content.ReadAsStringAsync();
                                var updatedPaymentResponse = JsonSerializer.Deserialize<APIResponse<AccountVipSubscriptionDTO>>(updatedResponseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                                if (updatedPaymentResponse?.Code == "1000" && updatedPaymentResponse.Result != null)
                                {
                                    subscription = updatedPaymentResponse.Result;
                                }
                            }
                            else
                            {
                                _logger.LogWarning("Failed to fetch updated subscription: StatusCode={StatusCode}", updatedResponse.StatusCode);
                            }
                        }
                    }
                }
                else
                {
                    _logger.LogError("API Error in Success: {ResponseContent}", successResponseContent);
                    ViewBag.ErrorMessage = $"There was an error processing payment. Details: {successResponseContent}";
                }

                return View("Success", subscription);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Success for orderCode: {OrderCode}", orderCode);
                ViewBag.ErrorMessage = "System error.";
                return View("Success", new AccountVipSubscriptionDTO { OrderCode = orderCode, StatusPayment = "Unknown" });
            }
        }

        // GET: Payment/Cancel
        // GET: Payment/Cancel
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

                var response = await _httpClient.GetAsync($"{_apiUrl}/Payments/cancel?orderCode={orderCode}&status={status}");
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("API Error in Cancel: {ErrorContent}", errorContent);
                    return RedirectToAction("Error", "Home", new { message = $"Cancel payment failed: {errorContent}" });
                }

                var responseJson = await response.Content.ReadAsStringAsync();
                var paymentResponse = JsonSerializer.Deserialize<APIResponse<AccountVipSubscriptionDTO>>(responseJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (paymentResponse?.Code != "1000" || paymentResponse.Result == null)
                {
                    _logger.LogWarning("Cancel failed for orderCode: {OrderCode}, Code: {Code}", orderCode, paymentResponse?.Code ?? "Unknown");
                    return RedirectToAction("Error", "Home", new { message = $"Payment cancellation failed. Error code: {paymentResponse?.Code}" });
                }

                return View("Cancel", paymentResponse.Result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception in Cancel for orderCode: {OrderCode}", orderCode);
                return RedirectToAction("Error", "Home", new { message = $"System error: {ex.Message}" });
            }
        }

        // GET: Payment/HistoryPayment
        [HttpGet]
        public async Task<IActionResult> HistoryPayment()
        {
            var (isAuthenticated, accountId, _) = GetUserInfo();
            if (!isAuthenticated)
            {
                var returnUrl = Url.Action("HistoryPayment", "Payment");
                return RedirectToAction("Login", "Authentication", new { returnUrl });
            }

            await RefreshTokenIfNeeded();

            try
            {
                _logger.LogInformation("Fetching payment history for AccountID: {AccountId}", accountId);
                var response = await _httpClient.GetAsync($"{_apiUrl}/Payments/GetByAccountId?accountId={accountId}");
                var responseContent = await response.Content.ReadAsStringAsync();
                _logger.LogInformation("API Response Content: {ResponseContent}", responseContent);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("API Error: {ResponseContent}", responseContent);
                    ViewBag.ErrorMessage = "Unable to retrieve payment history. Please try again later.";
                    return View("HistoryPayment", new List<AccountVipSubscriptionDTO>());
                }

                var paymentResponse = JsonSerializer.Deserialize<APIResponse<List<AccountVipSubscriptionDTO>>>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (paymentResponse == null || paymentResponse.Code != "1000" || paymentResponse.Result == null)
                {
                    _logger.LogWarning("Invalid API response: {ResponseContent}", responseContent);
                    ViewBag.ErrorMessage = "No payment history data available.";
                    return View("HistoryPayment", new List<AccountVipSubscriptionDTO>());
                }

                return View("HistoryPayment", paymentResponse.Result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in HistoryPayment for AccountID: {AccountId}", accountId);
                ViewBag.ErrorMessage = "System error. Please try again later.";
                return View("HistoryPayment", new List<AccountVipSubscriptionDTO>());
            }
        }


        // GET: Payment/ManagePayment
        [HttpGet]
        [Authorize] // Yêu cầu đăng nhập
        public async Task<IActionResult> ManagePayment()
        {
            var (isAuthenticated, accountId, role) = GetUserInfo();
            if (!isAuthenticated)
            {
                var returnUrl = Url.Action("ManagePayment", "Payment");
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
                var response = await _httpClient.GetAsync($"{_apiUrl}/Payments/GetAllPayments");
                var responseContent = await response.Content.ReadAsStringAsync();
                _logger.LogInformation("API Response Content: {ResponseContent}", responseContent);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("API Error: {ResponseContent}", responseContent);
                    ViewBag.ErrorMessage = "Unable to retrieve payment history data. Please try again later.";
                    return View("ManagePayment", new List<AccountVipSubscriptionDTO>());
                }

                var paymentResponse = JsonSerializer.Deserialize<APIResponse<List<AccountVipSubscriptionDTO>>>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (paymentResponse == null || paymentResponse.Code != "1000" || paymentResponse.Result == null)
                {
                    _logger.LogWarning("Invalid API response: {ResponseContent}", responseContent);
                    ViewBag.ErrorMessage = "No payment history data available.";
                    return View("ManagePayment", new List<AccountVipSubscriptionDTO>());
                }

                return View("ManagePayment", paymentResponse.Result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in ManagePayment for admin (AccountID: {AccountId})", accountId);
                ViewBag.ErrorMessage = "System error. Please try again later.";
                return View("ManagePayment", new List<AccountVipSubscriptionDTO>());
            }
        }
    }
}