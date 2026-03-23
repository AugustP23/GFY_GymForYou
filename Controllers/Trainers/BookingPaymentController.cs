using GFY_GymForYou.Models.DTOs;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text;
using static GFY_GymForYou.Models.DTOs.PaymentBookingDTO;

namespace GFY_GymForYou.Controllers.Trainers
{
    public class BookingPaymentController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl;
        private readonly IConfiguration _configuration;
        private readonly ILogger<BookingPaymentController> _logger;

        public BookingPaymentController(HttpClient httpClient, IConfiguration configuration, ILogger<BookingPaymentController> logger)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _apiUrl = configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5214/apigateway";
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        private (bool IsAuthenticated, int AccountId, int Role, int? TrainerId) GetUserInfo()
        {
            var accountId = string.IsNullOrEmpty(HttpContext.Session.GetString("AccountID"))
                ? 0
                : int.Parse(HttpContext.Session.GetString("AccountID"));
            var role = string.IsNullOrEmpty(HttpContext.Session.GetString("RoleID"))
                ? 0
                : int.Parse(HttpContext.Session.GetString("RoleID"));
            var trainerId = string.IsNullOrEmpty(HttpContext.Session.GetString("TrainerID"))
                ? (int?)null
                : int.Parse(HttpContext.Session.GetString("TrainerID"));
            var isAuthenticated = accountId > 0;
            return (isAuthenticated, accountId, role, trainerId);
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

        // GET: BookingPayment/Checkout
        public async Task<IActionResult> Checkout(int? trainerTimeSlotId = null, int accountId = 0, decimal price = 0)
        {
            var (isAuthenticated, accountBOMId, _, trainerId) = GetUserInfo();
            if (!isAuthenticated || !trainerId.HasValue)
            {
                var returnUrl = Url.Action("Checkout", "BookingPayment", new { trainerTimeSlotId, accountId, price });
                return RedirectToAction("Login", "Authentication", new { returnUrl });
            }

            await RefreshTokenIfNeeded();

            try
            {
                _logger.LogInformation("Checkout called with trainerTimeSlotId={trainerTimeSlotId}, accountId={accountId}, price={price}", trainerTimeSlotId, accountId, price);

                if (!trainerTimeSlotId.HasValue || trainerTimeSlotId <= 0)
                {
                    _logger.LogWarning("No valid trainerTimeSlotId specified. trainerTimeSlotId={trainerTimeSlotId}", trainerTimeSlotId);
                    ViewBag.ErrorMessage = "Please select a slot to proceed.";
                    return View("~/Views/BookingPayment/Checkout.cshtml");
                }

                var slotDetailsResponse = await _httpClient.GetAsync($"{_apiUrl}/TrainerTimeSlot/{trainerTimeSlotId}");
                if (slotDetailsResponse.IsSuccessStatusCode)
                {
                    var json = await slotDetailsResponse.Content.ReadAsStringAsync();
                    var apiResponse = JsonSerializer.Deserialize<APIResponse<TrainerTimeSlotDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (apiResponse?.Code == "1000" && apiResponse.Result != null && apiResponse.Result.Status == "Available")
                    {
                        var slot = apiResponse.Result;
                        decimal totalPrice = slot.Price;

                        if (price > 0 && price != totalPrice)
                        {
                            _logger.LogWarning("Price mismatch for trainerTimeSlotId: {trainerTimeSlotId}. Expected: {TotalPrice}, Got: {Price}", trainerTimeSlotId, totalPrice, price);
                            ViewBag.ErrorMessage = "Invalid price.";
                            return View("~/Views/BookingPayment/Checkout.cshtml");
                        }

                        HttpContext.Session.SetInt32("TrainerTimeSlotId", trainerTimeSlotId.Value);
                        HttpContext.Session.SetString("Price", totalPrice.ToString());
                        ViewBag.TrainerTimeSlotId = trainerTimeSlotId.Value;
                        ViewBag.Price = totalPrice;
                        ViewBag.AccountId = accountId > 0 ? accountId : accountBOMId; // Sử dụng accountBOMId từ session nếu accountId = 0
                        ViewBag.Name = $"Slot Booking: {slot.Date:dd/MM/yyyy}";
                        ViewBag.Description = $"{slot.StartTime:hh\\:mm} to {slot.EndTime:hh\\:mm}";
                        return View("~/Views/BookingPayment/Checkout.cshtml");
                    }
                    else
                    {
                        _logger.LogWarning("Invalid or booked slot for trainerTimeSlotId: {trainerTimeSlotId}. Response: {Response}", trainerTimeSlotId, json);
                        ViewBag.ErrorMessage = "Selected slot is invalid or already booked. Please choose another.";
                        return View("~/Views/BookingPayment/Checkout.cshtml");
                    }
                }

                _logger.LogWarning("Failed to fetch slot details for trainerTimeSlotId: {trainerTimeSlotId}. Status: {StatusCode}", trainerTimeSlotId, slotDetailsResponse.StatusCode);
                ViewBag.ErrorMessage = "Error fetching slot information. Please try again.";
                return View("~/Views/BookingPayment/Checkout.cshtml");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Checkout for trainerTimeSlotId: {trainerTimeSlotId}", trainerTimeSlotId);
                ViewBag.ErrorMessage = $"System error: {ex.Message}";
                return View("~/Views/BookingPayment/Checkout.cshtml");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePayment([FromBody] PaymentBookingDTO.BookingPaymentCUDTO request)
        {
            var (isAuthenticated, accountId, _, _) = GetUserInfo();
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

                if (request.TrainerTimeSlotId <= 0)
                {
                    _logger.LogWarning("Invalid trainerTimeSlotId: {trainerTimeSlotId}", request.TrainerTimeSlotId);
                    return Json(new { success = false, message = "Trainer time slot is invalid." });
                }

                if (request.Price < 10000)
                {
                    _logger.LogWarning("Invalid price: {Price}. Minimum is 10,000 VND", request.Price);
                    return Json(new { success = false, message = "Invalid amount. Minimum amount is 10,000 VND." });
                }

                // Kiểm tra trạng thái slot hiện tại
                var checkPaymentResponse = await _httpClient.GetAsync($"{_apiUrl}/BookingPayment/GetByAccountId?accountId={accountId}");
                if (checkPaymentResponse.IsSuccessStatusCode)
                {
                    var checkJson = await checkPaymentResponse.Content.ReadAsStringAsync();
                    var checkResponse = JsonSerializer.Deserialize<APIResponse<List<BookingPaymentDTO>>>(checkJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (checkResponse?.Code == "1000" && checkResponse.Result != null)
                    {
                        var activePayment = checkResponse.Result.FirstOrDefault(s => s.Status == "Active" && s.TrainerTimeSlotId == request.TrainerTimeSlotId);
                        if (activePayment != null)
                        {
                            return Json(new { success = false, message = "This slot is already booked!", stayOnPage = true });
                        }
                    }
                }

                var cancelUrl = _configuration["PaymentBookingSettings:CancelUrl"];
                var returnUrl = _configuration["PaymentBookingSettings:ReturnUrl"];

                if (string.IsNullOrEmpty(cancelUrl) || string.IsNullOrEmpty(returnUrl))
                {
                    _logger.LogWarning("PaymentBookingSettings are not configured correctly: CancelUrl={CancelUrl}, ReturnUrl={ReturnUrl}", cancelUrl, returnUrl);
                    return Json(new { success = false, message = "Invalid payment configuration." });
                }

                _logger.LogInformation("Using CancelUrl: {CancelUrl}, ReturnUrl: {ReturnUrl}", cancelUrl, returnUrl);

                int orderCode = (int)(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() % 1000000) + new Random().Next(1000, 9999);

                var requestData = new
                {
                    AccountId = accountId,
                    TrainerTimeSlotId = request.TrainerTimeSlotId,
                    Price = request.Price,
                    Name = request.Name ?? $"Slot Booking {request.TrainerTimeSlotId}",
                    Description = request.Description ?? $"Payment for slot ID: {request.TrainerTimeSlotId}",
                    CancelUrl = cancelUrl,
                    ReturnUrl = returnUrl,
                    Status = "Pending",
                    OrderCode = orderCode.ToString(),
                    StatusPayment = "Pending"
                };

                var jsonContent = JsonSerializer.Serialize(requestData);
                _logger.LogInformation("Request to {ApiUrl}/BookingPayment/checkout: {JsonContent}", _apiUrl, jsonContent);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{_apiUrl}/BookingPayment/checkout", content);

                var responseContent = await response.Content.ReadAsStringAsync();
                _logger.LogInformation("API Response Content: {ResponseContent}", responseContent);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("API Error: {ResponseContent}", responseContent);
                    var apiResponse = JsonSerializer.Deserialize<APIResponse<BookingPaymentDTO>>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    var message = apiResponse?.Code switch
                    {
                        "1001" => "Tài khoản không tồn tại.",
                        "1003" => $"Lỗi hệ thống từ Payment Service. Chi tiết: {responseContent}",
                        "1004" => "Số tiền không hợp lệ. Số tiền tối thiểu là 10,000 VND.",
                        _ => $"Không thể kết nối Payment Service. Mã trạng thái: {response.StatusCode}. Chi tiết: {responseContent}"
                    };
                    return Json(new { success = false, message = message });
                }

                var paymentResponse = JsonSerializer.Deserialize<APIResponse<BookingPaymentDTO>>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (paymentResponse == null || paymentResponse.Result == null)
                {
                    _logger.LogError("Failed to deserialize API response or result is null: Response={ResponseContent}", responseContent);
                    return Json(new { success = false, message = "Lỗi hệ thống: Không thể phân tích dữ liệu từ Payment Service." });
                }

                if (string.IsNullOrEmpty(paymentResponse.Result.OrderCode) || string.IsNullOrEmpty(paymentResponse.Result.CheckoutUrl))
                {
                    _logger.LogError("API Response contains invalid data: OrderCode={OrderCode}, CheckoutUrl={CheckoutUrl}",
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

        // GET: BookingPayment/Success
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Success(string orderCode, string status, string paymentLinkId, string code, string id, bool cancel)
        {
            _logger.LogInformation("Nhận callback từ PayOS: orderCode={OrderCode}, status={Status}, paymentLinkId={PaymentLinkId}, code={Code}, id={Id}, cancel={Cancel}",
                orderCode, status, paymentLinkId, code, id, cancel);

            try
            {
                if (string.IsNullOrEmpty(orderCode) || string.IsNullOrEmpty(status))
                {
                    _logger.LogWarning("Thiếu orderCode hoặc status trong callback từ PayOS");
                    ViewBag.ErrorMessage = "Thông tin thanh toán không hợp lệ.";
                    return View("~/Views/BookingPayment/Success.cshtml", new BookingPaymentDTO { OrderCode = orderCode, StatusPayment = "Unknown" });
                }

                // Gọi API để xử lý thanh toán
                var successResponse = await _httpClient.GetAsync($"{_apiUrl}/BookingPayment/success?orderCode={orderCode}&status={status}");
                var successResponseContent = await successResponse.Content.ReadAsStringAsync();
                _logger.LogInformation("Phản hồi API Success: {ResponseContent}", successResponseContent);

                var payment = new BookingPaymentDTO
                {
                    OrderCode = orderCode,
                    StatusPayment = status == "PAID" ? "PAID" : "Pending",
                    Status = status == "PAID" ? "Active" : "Pending"
                };

                if (successResponse.IsSuccessStatusCode)
                {
                    var successPaymentResponse = JsonSerializer.Deserialize<APIResponse<BookingPaymentDTO>>(successResponseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (successPaymentResponse?.Code == "1000" && successPaymentResponse.Result != null)
                    {
                        _logger.LogInformation("Thanh toán thành công cho orderCode: {OrderCode}", orderCode);
                        payment = successPaymentResponse.Result;
                    }
                    else
                    {
                        _logger.LogError("Lỗi API trong Success: {ResponseContent}", successResponseContent);

                    }
                }
                else
                {
                    _logger.LogError("Lỗi API trong Success: {ResponseContent}", successResponseContent);
                    ViewBag.ErrorMessage = $"Có lỗi xảy ra khi xử lý thanh toán. Chi tiết: {successResponseContent}";
                }

                // Gán thông tin từ session nếu cần
                var accountId = HttpContext.Session.GetInt32("AccountID") ?? 0;
                var selectedSlotIds = HttpContext.Session.GetString("SelectedSlotIds")?.Split(',').Select(int.Parse).ToList() ?? new List<int>();
                var price = decimal.Parse(HttpContext.Session.GetString("Price") ?? "0");

                payment.AccountId = payment.AccountId > 0 ? payment.AccountId : accountId;
                payment.TrainerTimeSlotId = payment.TrainerTimeSlotId > 0 ? payment.TrainerTimeSlotId : selectedSlotIds.FirstOrDefault();
                payment.Price = payment.Price > 0 ? payment.Price : price;
                payment.StartDate = payment.StartDate ?? DateTime.Now;

                return View("~/Views/BookingPayment/Success.cshtml", payment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi trong Success cho orderCode: {OrderCode}", orderCode);
                ViewBag.ErrorMessage = $"Lỗi hệ thống: {ex.Message}";
                return View("~/Views/BookingPayment/Success.cshtml", new BookingPaymentDTO { OrderCode = orderCode, StatusPayment = "Unknown" });
            }
        }

        // GET: BookingPayment/Cancel
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Cancel(string orderCode, string status, string paymentLinkId, string code, string id, bool cancel)
        {
            _logger.LogInformation("Nhận callback từ PayOS (Cancel): orderCode={OrderCode}, status={Status}, paymentLinkId={PaymentLinkId}, code={Code}, id={Id}, cancel={Cancel}",
                orderCode, status, paymentLinkId, code, id, cancel);

            try
            {
                if (string.IsNullOrEmpty(orderCode) || string.IsNullOrEmpty(status))
                {
                    _logger.LogWarning("Thiếu orderCode hoặc status trong callback từ PayOS");
                    return RedirectToAction("Error", "Home", new { message = "Thông tin thanh toán không hợp lệ." });
                }

                var response = await _httpClient.GetAsync($"{_apiUrl}/BookingPayment/cancel?orderCode={orderCode}&status={status}");
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Lỗi API trong Cancel: {ErrorContent}", errorContent);
                    return RedirectToAction("Error", "Home", new { message = $"Hủy thanh toán thất bại: {errorContent}" });
                }

                var responseJson = await response.Content.ReadAsStringAsync();
                var paymentResponse = JsonSerializer.Deserialize<APIResponse<BookingPaymentDTO>>(responseJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (paymentResponse?.Code != "1000" || paymentResponse.Result == null)
                {
                    _logger.LogWarning("Hủy thất bại cho orderCode: {OrderCode}, Code: {Code}", orderCode, paymentResponse?.Code ?? "Unknown");
                    return RedirectToAction("Error", "Home", new { message = $"Hủy thanh toán thất bại. Mã lỗi: {paymentResponse?.Code}" });
                }

                return View("~/Views/BookingPayment/Cancel.cshtml", paymentResponse.Result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi trong Cancel cho orderCode: {OrderCode}", orderCode);
                return RedirectToAction("Error", "Home", new { message = $"Lỗi hệ thống: {ex.Message}" });
            }
        }

        // GET: BookingPayment/HistoryPayment
        [HttpGet]
        public async Task<IActionResult> HistoryPayment()
        {
            var (isAuthenticated, accountId, _, _) = GetUserInfo();
            if (!isAuthenticated)
            {
                var returnUrl = Url.Action("HistoryPayment", "BookingPayment");
                return RedirectToAction("Login", "Authentication", new { returnUrl });
            }

            await RefreshTokenIfNeeded();

            try
            {
                _logger.LogInformation("Lấy lịch sử thanh toán cho AccountID: {AccountId}", accountId);
                var response = await _httpClient.GetAsync($"{_apiUrl}/BookingPayment/GetByAccountId?accountId={accountId}");
                var responseContent = await response.Content.ReadAsStringAsync();
                _logger.LogInformation("Nội dung phản hồi API: {ResponseContent}", responseContent);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Lỗi API: {ResponseContent}", responseContent);
                    ViewBag.ErrorMessage = "Không thể lấy lịch sử thanh toán. Vui lòng thử lại sau.";
                    return View("~/Views/BookingPayment/HistoryPayment.cshtml", new List<BookingPaymentDTO>());
                }

                var paymentResponse = JsonSerializer.Deserialize<APIResponse<List<BookingPaymentDTO>>>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (paymentResponse == null || paymentResponse.Code != "1000" || paymentResponse.Result == null)
                {
                    _logger.LogWarning("Phản hồi API không hợp lệ: {ResponseContent}", responseContent);
                    ViewBag.ErrorMessage = "Không có dữ liệu lịch sử thanh toán.";
                    return View("~/Views/BookingPayment/HistoryPayment.cshtml", new List<BookingPaymentDTO>());
                }

                return View("~/Views/BookingPayment/HistoryPayment.cshtml", paymentResponse.Result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi trong HistoryPayment cho AccountID: {AccountId}", accountId);
                ViewBag.ErrorMessage = "Lỗi hệ thống. Vui lòng thử lại sau.";
                return View("~/Views/BookingPayment/HistoryPayment.cshtml", new List<BookingPaymentDTO>());
            }
        }

        // GET: BookingPayment/ManagePayment
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> ManagePayment()
        {
            var (isAuthenticated, accountId, role, _) = GetUserInfo();
            if (!isAuthenticated)
            {
                var returnUrl = Url.Action("ManagePayment", "BookingPayment");
                return RedirectToAction("Login", "Authentication", new { returnUrl });
            }

            if (role != 1)
            {
                _logger.LogWarning("Truy cập không được phép vào ManagePayment bởi AccountID: {AccountId}, Role: {Role}", accountId, role);
                return RedirectToAction("Error", "Home", new { message = "Bạn không có quyền truy cập trang này." });
            }

            await RefreshTokenIfNeeded();

            try
            {
                _logger.LogInformation("Lấy tất cả lịch sử thanh toán cho admin (AccountID: {AccountId})", accountId);
                var response = await _httpClient.GetAsync($"{_apiUrl}/BookingPayment/GetAllPayments");
                var responseContent = await response.Content.ReadAsStringAsync();
                _logger.LogInformation("Nội dung phản hồi API: {ResponseContent}", responseContent);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Lỗi API: {ResponseContent}", responseContent);
                    ViewBag.ErrorMessage = "Không thể lấy dữ liệu lịch sử thanh toán. Vui lòng thử lại sau.";
                    return View("~/Views/BookingPayment/ManagePayment.cshtml", new List<BookingPaymentDTO>());
                }

                var paymentResponse = JsonSerializer.Deserialize<APIResponse<List<BookingPaymentDTO>>>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (paymentResponse == null || paymentResponse.Code != "1000" || paymentResponse.Result == null)
                {
                    _logger.LogWarning("Phản hồi API không hợp lệ: {ResponseContent}", responseContent);
                    ViewBag.ErrorMessage = "Không có dữ liệu lịch sử thanh toán.";
                    return View("~/Views/BookingPayment/ManagePayment.cshtml", new List<BookingPaymentDTO>());
                }

                return View("~/Views/BookingPayment/ManagePayment.cshtml", paymentResponse.Result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi trong ManagePayment cho admin (AccountID: {AccountId})", accountId);
                ViewBag.ErrorMessage = "Lỗi hệ thống. Vui lòng thử lại sau.";
                return View("~/Views/BookingPayment/ManagePayment.cshtml", new List<BookingPaymentDTO>());
            }
        }
    }
}