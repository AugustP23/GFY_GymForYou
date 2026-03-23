using GFY_GymForYou.HttpResponse;
using GFY_GymForYou.Models.DTOs;
using GFY_GymForYou.UtilityTools;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using MimeKit;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.IO;
using ClosedXML.Extensions;
using ClosedXML.Excel;

namespace GFY_GymForYou.Controllers.Admin
{
    [Route("Admin/[controller]/[action]")]
    public class DashboardController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly IWebHostEnvironment _environment;
        private readonly string _apiUrl = "http://localhost:5214/apigateway";

        public DashboardController(HttpClient httpClient, IWebHostEnvironment environment)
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
            try
            {
                // Gọi API CountAllUsers
                var countAllUsersResponse = await _httpClient.GetAsync($"{_apiUrl}/Account/CountAllUsers");
                countAllUsersResponse.EnsureSuccessStatusCode();
                var countAllUsersJson = await countAllUsersResponse.Content.ReadAsStringAsync();
                var countAllUsersResult = JsonSerializer.Deserialize<APIResponse<int>>(countAllUsersJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (countAllUsersResult == null || countAllUsersResult.Code != "1000")
                {
                    ViewBag.Error = "Không thể lấy tổng số người dùng.";
                    ViewBag.TotalUsers = 0;
                }
                else
                {
                    ViewBag.TotalUsers = countAllUsersResult.Result;
                }

                // Gọi API CountUsersByWeek
                var countUsersByWeekResponse = await _httpClient.GetAsync($"{_apiUrl}/Account/CountUsersByWeek");
                countUsersByWeekResponse.EnsureSuccessStatusCode();
                var countUsersByWeekJson = await countUsersByWeekResponse.Content.ReadAsStringAsync();
                var countUsersByWeekResult = JsonSerializer.Deserialize<APIResponse<UsersByWeek>>(countUsersByWeekJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (countUsersByWeekResult == null || countUsersByWeekResult.Code != "1000")
                {
                    ViewBag.Error = (string.IsNullOrEmpty(ViewBag.Error) ? "" : ViewBag.Error + " ") + "Không thể lấy dữ liệu người dùng theo tuần.";
                    ViewBag.OldUsers = 0;
                    ViewBag.NewUsers = 0;
                }
                else
                {
                    ViewBag.OldUsers = countUsersByWeekResult.Result.OldUsers;
                    ViewBag.NewUsers = countUsersByWeekResult.Result.NewUsers;
                }

                // Gọi API CountAllTrainers
                var countAllTrainersResponse = await _httpClient.GetAsync($"{_apiUrl}/Trainers/CountAllTrainers");
                countAllTrainersResponse.EnsureSuccessStatusCode();
                var countAllTrainersJson = await countAllTrainersResponse.Content.ReadAsStringAsync();
                var countAllTrainersResult = JsonSerializer.Deserialize<APIResponse<int>>(countAllTrainersJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (countAllTrainersResult == null || countAllTrainersResult.Code != "1000")
                {
                    ViewBag.Error = (string.IsNullOrEmpty(ViewBag.Error) ? "" : ViewBag.Error + " ") + "Không thể lấy tổng số huấn luyện viên.";
                    ViewBag.TrainerCount = 0;
                }
                else
                {
                    ViewBag.TrainerCount = countAllTrainersResult.Result;
                }

                // Gọi API CountTrainersByWeek
                var countTrainersByWeekResponse = await _httpClient.GetAsync($"{_apiUrl}/Trainers/CountTrainersByWeek");
                countTrainersByWeekResponse.EnsureSuccessStatusCode();
                var countTrainersByWeekJson = await countTrainersByWeekResponse.Content.ReadAsStringAsync();
                var countTrainersByWeekResult = JsonSerializer.Deserialize<APIResponse<TrainersByWeekDTO>>(countTrainersByWeekJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (countTrainersByWeekResult == null || countTrainersByWeekResult.Code != "1000")
                {
                    ViewBag.Error = (string.IsNullOrEmpty(ViewBag.Error) ? "" : ViewBag.Error + " ") + "Không thể lấy dữ liệu huấn luyện viên theo tuần.";
                    ViewBag.OldTrainers = 0;
                    ViewBag.NewTrainers = 0;
                }
                else
                {
                    ViewBag.OldTrainers = countTrainersByWeekResult.Result.OldTrainers;
                    ViewBag.NewTrainers = countTrainersByWeekResult.Result.NewTrainers;
                }

                // Gọi API CountAllExercise
                var countAllExerciseResponse = await _httpClient.GetAsync($"{_apiUrl}/Exercises/CountAllExercise");
                countAllExerciseResponse.EnsureSuccessStatusCode();
                var countAllExerciseJson = await countAllExerciseResponse.Content.ReadAsStringAsync();
                var countAllExerciseResult = JsonSerializer.Deserialize<APIResponse<int>>(countAllExerciseJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (countAllExerciseResult == null || countAllExerciseResult.Code != "1000")
                {
                    ViewBag.Error = (string.IsNullOrEmpty(ViewBag.Error) ? "" : ViewBag.Error + " ") + "Không thể lấy tổng số exercise.";
                    ViewBag.ExCount = 0;
                }
                else
                {
                    ViewBag.ExCount = countAllExerciseResult.Result;
                }

                // Gọi API GetTotalPriceByPaidAndActive
                var totalPriceResponse = await _httpClient.GetAsync($"{_apiUrl}/Payments/GetTotalPriceByPaidAndActive");
                totalPriceResponse.EnsureSuccessStatusCode();
                var totalPriceJson = await totalPriceResponse.Content.ReadAsStringAsync();
                var totalPriceResult = JsonSerializer.Deserialize<APIResponse<decimal>>(totalPriceJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (totalPriceResult == null || totalPriceResult.Code != "1000")
                {
                    ViewBag.Error = (string.IsNullOrEmpty(ViewBag.Error) ? "" : ViewBag.Error + " ") + "Không thể lấy tổng doanh thu từ các gói VIP.";
                    ViewBag.TotalRevenue = 0m;
                }
                else
                {
                    ViewBag.TotalRevenue = totalPriceResult.Result;
                }

                var dailyRevenueResponse = await _httpClient.GetAsync($"{_apiUrl}/Payments/GetDailyRevenueAndCount");
                dailyRevenueResponse.EnsureSuccessStatusCode();
                var dailyRevenueJson = await dailyRevenueResponse.Content.ReadAsStringAsync();
                Console.WriteLine($"GetDailyRevenueAndCount response: {dailyRevenueJson}");
                var dailyRevenueResult = JsonSerializer.Deserialize<APIResponse<DailyRevenueDTO>>(dailyRevenueJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (dailyRevenueResult == null || dailyRevenueResult.Code != "1000" || dailyRevenueResult.Result == null)
                {
                    ViewBag.Error = (string.IsNullOrEmpty(ViewBag.Error) ? "" : ViewBag.Error + " ") + "Không thể lấy doanh thu và số giao dịch hôm nay.";
                    ViewBag.TodaySales = 0m;
                    ViewBag.TransactionCount = 0;
                }
                else
                {
                    ViewBag.TodaySales = dailyRevenueResult.Result.TotalRevenue;
                    ViewBag.TransactionCount = dailyRevenueResult.Result.TransactionCount;
                }

                return View("~/Views/Admin/Dashboard/Index.cshtml");
            }
            catch (HttpRequestException ex)
            {
                ViewBag.Error = $"Lỗi khi gọi API: {ex.Message}";
                ViewBag.TotalUsers = 0;
                ViewBag.OldUsers = 0;
                ViewBag.NewUsers = 0;
                ViewBag.TrainerCount = 0;
                ViewBag.OldTrainers = 0;
                ViewBag.NewTrainers = 0;
                ViewBag.ExCount = 0;
                ViewBag.TotalRevenue = 0m;
                ViewBag.TodaySales = 0m;
                ViewBag.TransactionCount = 0;
                return View("~/Views/Admin/Dashboard/Index.cshtml");
            }
        }


        public async Task<IActionResult> Earning(int year = 0, int month = 0, DateTime? startDate = null, DateTime? endDate = null)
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
                if (year == 0) year = DateTime.Now.Year;
                if (month == 0) month = DateTime.Now.Month;

                var monthlyEarnings = new Dictionary<int, double>();

                for (int m = 1; m <= 12; m++)
                {
                    var response = await _httpClient.GetAsync($"{_apiUrl}/Payments/GetTotalMonthEarning?year={year}&month={m}");
                    response.EnsureSuccessStatusCode();
                    var json = await response.Content.ReadAsStringAsync();
                    var result = JsonSerializer.Deserialize<APIResponse<double>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (result == null || result.Code != "1000")
                    {
                        monthlyEarnings[m] = 0.0;
                        ViewBag.Error += $" Không thể lấy doanh thu tháng {m}/{year}.";
                    }
                    else
                    {
                        monthlyEarnings[m] = result.Result;
                    }
                }

                double totalEarningsByYear = monthlyEarnings.Values.Sum();

                var totalPriceResponse = await _httpClient.GetAsync($"{_apiUrl}/Payments/GetTotalPriceByPaidAndActive");
                totalPriceResponse.EnsureSuccessStatusCode();
                var totalPriceJson = await totalPriceResponse.Content.ReadAsStringAsync();
                var totalPriceResult = JsonSerializer.Deserialize<APIResponse<decimal>>(totalPriceJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                ViewBag.TotalRevenue = totalPriceResult?.Code == "1000" ? totalPriceResult.Result : 0m;

                List<DailyEarningResponseDTO> dailyEarnings = new();

                // ✅ Nếu có khoảng thời gian thì gọi API theo range
                if (startDate.HasValue && endDate.HasValue)
                {
                    var rangeResponse = await _httpClient.GetAsync($"{_apiUrl}/Payments/GetRevenueByDateRange?startDate={startDate.Value:yyyy-MM-dd}&endDate={endDate.Value:yyyy-MM-dd}");
                    rangeResponse.EnsureSuccessStatusCode();
                    var rangeJson = await rangeResponse.Content.ReadAsStringAsync();
                    var rangeResult = JsonSerializer.Deserialize<APIResponse<List<DailyRangeEarningResponseDTO>>>(rangeJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    
if (rangeResult?.Code == "1000")
                    {
                        dailyEarnings = rangeResult.Result.Select(x => new DailyEarningResponseDTO
                        {
                            Date = x.Date,
                            Earning = x.TotalRevenue,
                            TransactionCount = x.TransactionCount
                        }).ToList();
                    }
                    else
                    {
                        ViewBag.Error += " Không thể lấy doanh thu theo khoảng thời gian.";
                    }
                }
                else
                {
                    // ❗ Nếu không có khoảng thời gian, dùng API theo tháng như cũ
                    var dailyEarningsResponse = await _httpClient.GetAsync($"{_apiUrl}/Payments/GetDailyEarnings?year={year}&month={month}");
                    dailyEarningsResponse.EnsureSuccessStatusCode();
                    var dailyEarningsJson = await dailyEarningsResponse.Content.ReadAsStringAsync();
                    var dailyEarningsResult = JsonSerializer.Deserialize<APIResponse<List<DailyEarningResponseDTO>>>(dailyEarningsJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (dailyEarningsResult?.Code == "1000")
                    {
                        dailyEarnings = dailyEarningsResult.Result;
                    }
                    else
                    {
                        ViewBag.Error += $" Không thể lấy doanh thu hàng ngày tháng {month}/{year}.";
                    }
                }

                double currentMonthEarnings = monthlyEarnings.ContainsKey(DateTime.Now.Month) ? monthlyEarnings[DateTime.Now.Month] : 0.0;

                ViewBag.Year = year;
                ViewBag.Month = month;
                ViewBag.MonthlyEarnings = monthlyEarnings;
                ViewBag.TotalEarningsByYear = totalEarningsByYear;
                ViewBag.DailyEarnings = dailyEarnings;
                ViewBag.CurrentMonthEarnings = currentMonthEarnings;
                ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
                ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");

                return View("~/Views/Admin/Dashboard/Earning.cshtml");
            }
            catch (HttpRequestException ex)
            {
                ViewBag.Error = $"Lỗi khi gọi API: {ex.Message}";
                ViewBag.Year = year == 0 ? DateTime.Now.Year : year;
                ViewBag.Month = month == 0 ? DateTime.Now.Month : month;
                ViewBag.MonthlyEarnings = new Dictionary<int, double>();
                ViewBag.TotalEarningsByYear = 0.0;
                ViewBag.TotalRevenue = 0m;
                ViewBag.DailyEarnings = new List<DailyEarningResponseDTO>();
                ViewBag.CurrentMonthEarnings = 0.0;
                return View("~/Views/Admin/Dashboard/Earning.cshtml");
            }
        }

        public async Task<IActionResult> ExportEarningToExcel(int year = 0, int month = 0, DateTime? startDate = null, DateTime? endDate = null)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            if (year == 0) year = DateTime.Now.Year;
            if (month == 0) month = DateTime.Now.Month;

            var dailyEarnings = new List<DailyEarningResponseDTO>();

            // Lấy dữ liệu từ API
            if (startDate.HasValue && endDate.HasValue)
            {
                var response = await _httpClient.GetAsync($"{_apiUrl}/Payments/GetRevenueByDateRange?startDate={startDate.Value:yyyy-MM-dd}&endDate={endDate.Value:yyyy-MM-dd}");
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<APIResponse<List<DailyRangeEarningResponseDTO>>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (result?.Code == "1000")
                {
                    dailyEarnings = result.Result.Select(x => new DailyEarningResponseDTO
                    {
                        Date = x.Date,
                        Earning = x.TotalRevenue,
                        TransactionCount = x.TransactionCount
                    }).ToList();
                }
            }
            else
            {
                var response = await _httpClient.GetAsync($"{_apiUrl}/Payments/GetDailyEarnings?year={year}&month={month}");
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<APIResponse<List<DailyEarningResponseDTO>>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (result?.Code == "1000")
                {
                    dailyEarnings = result.Result;
                }
            }

            var templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Resources", "Template", "EarningsTemplate.xlsx");
            using var workbook = new XLWorkbook(templatePath);
            var worksheet = workbook.Worksheet("Sheet1");

            // ✅ Header chính
            worksheet.Cell("A1").Value = "GYM FOR YOU";
            worksheet.Range("A1:C1").Merge();
            worksheet.Cell("A1").Style.Font.Bold = true;
            worksheet.Cell("A1").Style.Font.FontSize = 16;
            worksheet.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            // ✅ Tiêu đề báo cáo
            worksheet.Cell("A2").Value = "EARNING REPORT";
            worksheet.Range("A2:C2").Merge();
            worksheet.Cell("A2").Style.Font.Bold = true;
            worksheet.Cell("A2").Style.Font.FontSize = 14;
            worksheet.Cell("A2").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            // ✅ Thời gian thống kê
            string durationText = startDate.HasValue && endDate.HasValue
                ? $"From {startDate.Value:dd/MM/yyyy} to {endDate.Value:dd/MM/yyyy}"
                : $"Month {month:00}/{year}";
            worksheet.Cell("A3").Value = durationText;
            worksheet.Range("A3:C3").Merge();
            worksheet.Cell("A3").Style.Font.Italic = true;
            worksheet.Cell("A3").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            // ✅ Header bảng
            int startRow = 5;
            worksheet.Cell(startRow, 1).Value = "Date";
            worksheet.Cell(startRow, 2).Value = "Quantity Sold";
            worksheet.Cell(startRow, 3).Value = "Revenue";
            var headerRange = worksheet.Range(startRow, 1, startRow, 3);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
            headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            // ✅ Ghi dữ liệu
            for (int i = 0; i < dailyEarnings.Count; i++)
            {
                var row = startRow + 1 + i;
                worksheet.Cell(row, 1).Value = dailyEarnings[i].Date.ToString("yyyy-MM-dd");
                worksheet.Cell(row, 2).Value = dailyEarnings[i].TransactionCount;
                worksheet.Cell(row, 3).Value = dailyEarnings[i].Earning;
                worksheet.Cell(row, 3).Style.NumberFormat.Format = "#,##0 \"₫\""; // ✅ Định dạng VND
            }

            // ✅ Tổng kết
            int totalRow = startRow + 1 + dailyEarnings.Count;
            worksheet.Cell(totalRow, 2).Value = "Total Transactions";
            worksheet.Cell(totalRow, 2).Style.Font.Bold = true;
            worksheet.Cell(totalRow, 3).Value = dailyEarnings.Sum(x => x.TransactionCount);
            worksheet.Cell(totalRow, 3).Style.Font.Bold = true;

            worksheet.Cell(totalRow + 1, 2).Value = "Total Revenue";
            worksheet.Cell(totalRow + 1, 2).Style.Font.Bold = true;
            worksheet.Cell(totalRow + 1, 3).Value = dailyEarnings.Sum(x => x.Earning);
            worksheet.Cell(totalRow + 1, 3).Style.Font.Bold = true;
            worksheet.Cell(totalRow + 1, 3).Style.NumberFormat.Format = "#,##0 \"₫\""; // ✅ Định dạng VND

            // ✅ Ghi chú cuối trang
            int footerRow = totalRow + 3;
            worksheet.Cell(footerRow, 1).Value = "Generated by https://gymforyou.vn";
            worksheet.Range(footerRow, 1, footerRow, 3).Merge();
            worksheet.Cell(footerRow, 1).Style.Font.Italic = true;
            worksheet.Cell(footerRow, 1).Style.Font.FontColor = XLColor.Gray;
            worksheet.Cell(footerRow, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

            worksheet.Columns().AdjustToContents();

            var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;

            var fileName = startDate.HasValue && endDate.HasValue
                ? $"Earnings_{startDate.Value:ddMMyyyy}_{endDate.Value:ddMMyyyy}.xlsx"
                : $"Earnings_{month:00}_{year}.xlsx";

            return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        public async Task<IActionResult> GetAllCustomer(int page = 1, int pageSize = 10, string status = "")
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            var response = await _httpClient.GetAsync($"{_apiUrl}/Account/GetAll");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Message"] = "Không thể lấy danh sách người dùng";
                return View(new List<AccountDTO>());
            }

            var json = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<APIResponse<IEnumerable<AccountDTO>>>(
                json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            var allAccounts = apiResponse?.Result?
                .Where(a => a.RoleName == "Customer")
                .ToList() ?? new List<AccountDTO>();

            // Lọc theo trạng thái nếu có
            if (!string.IsNullOrEmpty(status))
            {
                allAccounts = allAccounts
                    .Where(c => c.Status?.Equals(status, StringComparison.OrdinalIgnoreCase) == true)
                    .ToList();
            }

            // Phân trang
            int totalItems = allAccounts.Count;
            var pagedData = allAccounts
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalItems = totalItems;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / pageSize);
            ViewBag.StatusFilter = status;

            return View("~/Views/Admin/Dashboard/GetAllCustomer.cshtml", pagedData);
        }


        [HttpGet("/Admin/Dashboard/DetailsCustomer/{id}")]
        public async Task<IActionResult> DetailsCustomer(int id)
        {

            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            if (string.IsNullOrEmpty(token))
            {
                ViewBag.Message = "Not logged in.";
                ViewBag.MessageType = "error";
                return View("~/Views/Admin/Dashboard/DetailsCustomer.cshtml", new AccountDTO());
            }

            try
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var response = await _httpClient.GetAsync($"{_apiUrl}/Account/GetAccountById/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Can't get customer information.";
                    ViewBag.MessageType = "error";
                    return View("~/Views/Admin/Dashboard/DetailsCustomer.cshtml", new AccountDTO());
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<AccountDTO>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (apiResponse?.Result == null || apiResponse.Result.RoleName != "Customer")
                {
                    ViewBag.Message = "No customer found or wrong customer type.";
                    ViewBag.MessageType = "error";
                    return View("~/Views/Admin/Dashboard/DetailsCustomer.cshtml", new AccountDTO());
                }

                return View("~/Views/Admin/Dashboard/DetailsCustomer.cshtml", apiResponse.Result);
            }
            catch (Exception ex)
            {
                ViewBag.Message = "System error: " + ex.Message;
                ViewBag.MessageType = "error";
                return View("~/Views/Admin/Dashboard/DetailsCustomer.cshtml", new AccountDTO());
            }
        }


        public IActionResult CreateCustomer()
        {
            return View("~/Views/Admin/Dashboard/CreateCustomer.cshtml");
        }

        // POST: Gửi form thêm
        [HttpPost]
        public async Task<IActionResult> CreateCustomer(AccountCUDTO dto)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            if (!ModelState.IsValid) return View(dto);

            var jsonContent = new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_apiUrl}/Account/Add", jsonContent);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("~/Views/Admin/Dashboard/GetAllCustomer.cshtml");
            }

            TempData["Message"] = "Error when add the acccunt.";
            return View(dto);
        }

        [HttpGet("/Admin/Dashboard/EditCustomer/{id}")]
        public async Task<IActionResult> EditCustomer(int id)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            if (string.IsNullOrEmpty(token))
            {
                ViewBag.Message = "Chưa đăng nhập.";
                ViewBag.MessageType = "error";
                return View("~/Views/Admin/Dashboard/EditCustomer.cshtml", new AccountCUDTO());
            }

            try
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var response = await _httpClient.GetAsync($"{_apiUrl}/Account/GetAccountById/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Can't get information account.";
                    ViewBag.MessageType = "error";
                    return View("~/Views/Admin/Dashboard/EditCustomer.cshtml", new AccountCUDTO());
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<AccountCUDTO>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (apiResponse?.Result == null)
                {
                    ViewBag.Message = "The account not exists.";
                    ViewBag.MessageType = "error";
                    return View("~/Views/Admin/Dashboard/EditCustomer.cshtml", new AccountCUDTO());
                }

                return View("~/Views/Admin/Dashboard/EditCustomer.cshtml", apiResponse.Result);
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Lỗi hệ thống: " + ex.Message;
                ViewBag.MessageType = "error";
                return View("~/Views/Admin/Dashboard/EditCustomer.cshtml", new AccountCUDTO());
            }
        }


        // ===== POST: Xử lý cập nhật thông tin =====
        [HttpPost]
        public async Task<IActionResult> EditCustomer([FromForm] AccountCUDTO updateDto, IFormFile Img)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            
            var refreshToken = HttpContext.Session.GetString("RefreshToken");
            var tokenExpiry = DateTime.Parse(HttpContext.Session.GetString("TokenExpiry"));

            try
            {
                //if (!ModelState.IsValid)
                //{
                //    ViewBag.Message = "Dữ liệu nhập chưa hợp lệ. Vui lòng kiểm tra lại.";
                //    ViewBag.MessageType = "error";
                //    return View("~/Views/Admin/Dashboard/EditCustomer.cshtml", updateDto);
                //}

                // Refresh token nếu cần    
                if (tokenExpiry.AddMinutes(5) <= DateTime.Now)
                {
                    var refreshRes = await _httpClient.PostAsJsonAsync($"{_apiUrl}/Authentication/RefeshToken", new { RefreshToken = refreshToken });
                    var refreshJson = await refreshRes.Content.ReadAsStringAsync();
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
                        ViewBag.Message = "Login session expired!";
                        ViewBag.MessageType = "error";
                        return View(updateDto);
                    }
                }

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                //// Upload ảnh nếu có
                //if (Img != null && Img.Length > 0)
                //{
                //    var fileName = $"{Guid.NewGuid()}_{Img.FileName}";
                //    var filePath = Path.Combine("wwwroot/upload", fileName);
                //    using var stream = new FileStream(filePath, FileMode.Create);
                //    await Img.CopyToAsync(stream);
                //    updateDto.Img = $"/upload/{fileName}";
                //}

                //// Nếu không có ảnh upload mới, giữ nguyên ảnh cũ bằng cách lấy từ DB
                //if (string.IsNullOrEmpty(updateDto.Img))
                //{
                //    var existingUserResponse = await _httpClient.GetAsync($"{_apiUrl}/Account/GetAccountById/{updateDto.Id}");
                //    if (existingUserResponse.IsSuccessStatusCode)
                //    {
                //        var existingUserJson = await existingUserResponse.Content.ReadAsStringAsync();
                //        var existingUser = JsonSerializer.Deserialize<APIResponse<AccountCUDTO>>(existingUserJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                //        updateDto.Img = existingUser?.Result?.Img;
                //    }
                //}

                //Hash password nếu nhập
                if (!string.IsNullOrWhiteSpace(updateDto.Password))
                    updateDto.Password = HashTool.Md5Hash(updateDto.Password);
                else
                    updateDto.Password = ""; // Để service xử lý giữ nguyên

                // Gửi dữ liệu cập nhật
                var jsonContent = new StringContent(JsonSerializer.Serialize(updateDto), Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"{_apiUrl}/Account/EditPersonalUser", jsonContent);
                var json = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<APIResponse<AccountCUDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                Console.WriteLine("JSON response: " + json);

                if (result?.Code == "1000")
                {
                    ViewBag.Message = "Update successful!";
                    ViewBag.MessageType = "success";
                }
                else
                {
                    ViewBag.Message = $"Failed update (Code: {result?.Code})";
                    ViewBag.MessageType = "error";
                }

                return View("~/Views/Admin/Dashboard/EditCustomer.cshtml", updateDto);
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Lỗi hệ thống: " + ex.Message;
                ViewBag.MessageType = "error";
                return View(updateDto);
            }
        }

        // Tách hàm đăng xuất session dùng chung
        private async Task LogoutSession()
        {
            HttpContext.Response.Clear();
            HttpContext.Session.Clear();
            _httpClient.DefaultRequestHeaders.Clear();
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }


        // POST: Xóa
        [HttpPost]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
           // var token = HttpContext.Session.GetString("JWTToken");
            var refreshToken = HttpContext.Session.GetString("RefreshToken");
            var tokenExpiry = DateTime.Parse(HttpContext.Session.GetString("TokenExpiry"));

            try
            {
                if (tokenExpiry.AddMinutes(5) <= DateTime.Now)
                {
                    var refreshRes = await _httpClient.PostAsJsonAsync($"{_apiUrl}/Authentication/RefeshToken", new { RefreshToken = refreshToken });
                    var refreshJson = await refreshRes.Content.ReadAsStringAsync();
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
                        ViewBag.Message = "Login session expired!";
                        ViewBag.MessageType = "error";
                        return View("Login", "Authentication");
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Message = "System error: " + ex.Message;
                ViewBag.MessageType = "error";
                return View();
            }

            var response = await _httpClient.DeleteAsync($"{_apiUrl}/Account/Delete/{id}");
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("GetAllCustomer", "Dashboard");
            }

            TempData["Message"] = "Error when delete account.";
            return RedirectToAction("~/Views/Admin/Dashboard/GetAllCustomer.cshtml");
        }

        [HttpGet("/Admin/Dashboard/BlockCustomer/{id}")]
        public async Task<IActionResult> BlockCustomer(int id)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");

            if (string.IsNullOrEmpty(token))
            {
                ViewBag.Message = "Not logged in to the website.";
                ViewBag.MessageType = "error";
                return View("~/Views/Admin/Dashboard/BlockCustomer.cshtml", new AccountDTO());
            }

            try
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var response = await _httpClient.GetAsync($"{_apiUrl}/Account/GetAccountById/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Can't get the account";
                    ViewBag.MessageType = "error";
                    return View("~/Views/Admin/Dashboard/BlockCustomer.cshtml", new AccountDTO());
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<AccountDTO>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (apiResponse?.Result == null)
                {
                    ViewBag.Message = "The account existed";
                    ViewBag.MessageType = "error";
                    return View("~/Views/Admin/Dashboard/BlockCustomer.cshtml", new AccountDTO());
                }

                return View("~/Views/Admin/Dashboard/BlockCustomer.cshtml", apiResponse.Result);
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Lỗi hệ thống: " + ex.Message;
                ViewBag.MessageType = "error";
                return View("~/Views/Admin/Dashboard/BlockCustomer.cshtml", new AccountDTO());
            }
        }

        [HttpPost]
        public async Task<IActionResult> BlockCustomer([FromForm] AccountCUDTO updateDto)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            //var token = HttpContext.Session.GetString("JWTToken");
            var refreshToken = HttpContext.Session.GetString("RefreshToken");
            var tokenExpiry = DateTime.Parse(HttpContext.Session.GetString("TokenExpiry"));

            try
            {
                if (tokenExpiry.AddMinutes(5) <= DateTime.Now)
                {
                    var refreshRes = await _httpClient.PostAsJsonAsync($"{_apiUrl}/Auth/RefeshToken", new { RefreshToken = refreshToken });
                    var refreshJson = await refreshRes.Content.ReadAsStringAsync();
                    var refreshData = JsonSerializer.Deserialize<APIResponse<ApplicationUser>>(refreshJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (refreshData?.Code == "1000")
                    {
                        token = refreshData.Result.Token;
                        HttpContext.Session.SetString("JWTToken", token);
                        HttpContext.Session.SetString("RefreshToken", refreshData.Result.RefreshToken);
                        HttpContext.Session.SetString("TokenExpiry", refreshData.Result.RefreshTokenExpiryTime.ToString());
                    }
                    else
                    {
                        await LogoutSession();
                        ViewBag.Message = "The login session has expired!";
                        ViewBag.MessageType = "error";
                        return RedirectToAction("Login", "Profile");
                    }
                }

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                // ❗ Chỉ giữ lại Id và Status
                var minimalDto = new
                {
                    Id = updateDto.Id,
                    Status = "Block"
                };

                var jsonContent = new StringContent(JsonSerializer.Serialize(minimalDto), Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"{_apiUrl}/Account/BlockCustomer", jsonContent);

                var json = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<APIResponse<AccountCUDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                Console.WriteLine(json);
                Console.WriteLine(result);


                if (result?.Code == "1000")
                {
                    TempData["Message"] = "The account is blocked.";
                    TempData["MessageType"] = "success";
                }
                else
                {
                    TempData["Message"] = "Can't block the account.";
                    TempData["MessageType"] = "error";
                }

                return RedirectToAction("GetAllCustomer");
            }
            catch (Exception ex)
            {
                ViewBag.Message = "System error: " + ex.Message;
                ViewBag.MessageType = "error";
                return View(updateDto);
            }
        }

        [HttpGet("/Admin/Dashboard/UnblockCustomer/{id}")]
        public async Task<IActionResult> UnblockCustomer(int id)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");

            if (string.IsNullOrEmpty(token))
            {
                ViewBag.Message = "Not logged in.";
                ViewBag.MessageType = "error";
                return View("~/Views/Admin/Dashboard/UnblockCustomer.cshtml", new AccountDTO());
            }

            try
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var response = await _httpClient.GetAsync($"{_apiUrl}/Account/GetAccountById/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Can't get the account";
                    ViewBag.MessageType = "error";
                    return View("~/Views/Admin/Dashboard/UnlockCustomer.cshtml", new AccountDTO());
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<AccountDTO>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (apiResponse?.Result == null)
                {
                    ViewBag.Message = "The account is not exist!";
                    ViewBag.MessageType = "error";
                    return View("~/Views/Admin/Dashboard/UnblockCustomer.cshtml", new AccountDTO());
                }

                return View("~/Views/Admin/Dashboard/UnblockCustomer.cshtml", apiResponse.Result);
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Lỗi hệ thống: " + ex.Message;
                ViewBag.MessageType = "error";
                return View("~/Views/Admin/Dashboard/UnblockCustomer.cshtml", new AccountDTO());
            }
        }

        [HttpPost]
        public async Task<IActionResult> UnblockCustomer([FromForm] AccountCUDTO updateDto)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            //var token = HttpContext.Session.GetString("JWTToken");
            var refreshToken = HttpContext.Session.GetString("RefreshToken");
            var tokenExpiry = DateTime.Parse(HttpContext.Session.GetString("TokenExpiry"));

            try
            {
                if (tokenExpiry.AddMinutes(5) <= DateTime.Now)
                {
                    var refreshRes = await _httpClient.PostAsJsonAsync($"{_apiUrl}/Auth/RefeshToken", new { RefreshToken = refreshToken });
                    var refreshJson = await refreshRes.Content.ReadAsStringAsync();
                    var refreshData = JsonSerializer.Deserialize<APIResponse<ApplicationUser>>(refreshJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (refreshData?.Code == "1000")
                    {
                        token = refreshData.Result.Token;
                        HttpContext.Session.SetString("JWTToken", token);
                        HttpContext.Session.SetString("RefreshToken", refreshData.Result.RefreshToken);
                        HttpContext.Session.SetString("TokenExpiry", refreshData.Result.RefreshTokenExpiryTime.ToString());
                    }
                    else
                    {
                        await LogoutSession();
                        ViewBag.Message = "The login session has expired!";
                        ViewBag.MessageType = "error";
                        return RedirectToAction("Login", "Profile");
                    }
                }

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                // ❗ Chỉ giữ lại Id và Status
                var minimalDto = new
                {
                    Id = updateDto.Id,
                    Status = "Active"
                };

                var jsonContent = new StringContent(JsonSerializer.Serialize(minimalDto), Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"{_apiUrl}/Account/BlockCustomer", jsonContent);

                var json = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<APIResponse<AccountCUDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                Console.WriteLine(json);
                Console.WriteLine(result);


                if (result?.Code == "1000")
                {
                    TempData["Message"] = "The account has been opened.";
                    TempData["MessageType"] = "success";
                }
                else
                {
                    TempData["Message"] = "Can not unlock account.";
                    TempData["MessageType"] = "error";
                }

                return RedirectToAction("GetAllCustomer");
            }
            catch (Exception ex)
            {
                ViewBag.Message = "System error: " + ex.Message;
                ViewBag.MessageType = "error";
                return View(updateDto);
            }
        }

        //-----Trainer Manager-------
        // GET: Index for CRUD operations
        [HttpGet]
        public async Task<IActionResult> IndexTrainer(string name, int page = 1)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            var role = HttpContext.Session.GetString("RoleID");
            if (role != "1")
            {
                return View("~/Views/Error/ErrorPage.cshtml");
            }

            try
            {
                int pageSize = 10; // 3 item mỗi trang
                string apiUrl = string.IsNullOrWhiteSpace(name)
                    ? $"{_apiUrl}/Trainers"
                    : $"{_apiUrl}/Trainers/search?query={Uri.EscapeDataString(name)}";

                var response = await _httpClient.GetAsync(apiUrl);
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Error retrieving the list of trainers.";
                    ViewBag.MessageType = "error";
                    ViewBag.SearchName = name;
                    return View("~/Views/Admin/Dashboard/IndexTrainer.cshtml", new List<TrainerDTO>());
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<List<TrainerDTO>>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiResponse?.Code != "1000")
                {
                    ViewBag.Message = "API error: " + (apiResponse?.Result?.ToString() ?? "Unknown");
                    ViewBag.MessageType = "error";
                    ViewBag.SearchName = name;
                    return View("~/Views/Admin/Dashboard/IndexTrainer.cshtml", new List<TrainerDTO>());
                }

                var trainers = apiResponse.Result ?? new List<TrainerDTO>();

                foreach (var trainer in trainers)
                {
                    if (!string.IsNullOrEmpty(trainer.AvatarUrl) && !trainer.AvatarUrl.StartsWith("http"))
                    {
                        trainer.AvatarUrl = $"http://localhost:5002/{trainer.AvatarUrl.TrimStart('/')}";
                    }
                }

                // Phân trang
                trainers = trainers.OrderByDescending(t => t.CreateDate).ToList();
                int totalItems = trainers.Count;
                int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);
                var pagedTrainers = trainers
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                // Truyền dữ liệu sang View
                ViewBag.CurrentPage = page;
                ViewBag.TotalPages = totalPages;
                ViewBag.SearchName = name;

                return View("~/Views/Admin/Dashboard/IndexTrainer.cshtml", pagedTrainers);
            }
            catch (Exception ex)
            {
                ViewBag.Message = "System error: " + ex.Message;
                ViewBag.MessageType = "error";
                ViewBag.SearchName = name;
                return View("~/Views/Admin/Dashboard/IndexTrainer.cshtml", new List<TrainerDTO>());
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int id, string status)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            if (string.IsNullOrEmpty(status) || (status != "InActive" && status != "Active"))
            {
                ViewBag.Message = "Invalid status.";
                ViewBag.MessageType = "error";
                return RedirectToAction(nameof(IndexTrainer));
            }

            try
            {
                // Fetch current trainer details
                var trainerResponse = await _httpClient.GetAsync($"{_apiUrl}/Trainers/{id}");
                if (!trainerResponse.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Trainer not found.";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(IndexTrainer));
                }

                var trainerJson = await trainerResponse.Content.ReadAsStringAsync();
                var trainerApiResponse = JsonSerializer.Deserialize<APIResponse<TrainerDTO>>(trainerJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (trainerApiResponse?.Code != "1000" || trainerApiResponse.Result == null)
                {
                    ViewBag.Message = "Unable to retrieve trainer information.";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(IndexTrainer));
                }

                var trainer = trainerApiResponse.Result;
                string currentStatus = trainer.Status;

                // Prepare status update data
                var statusUpdate = new TrainerStatusUpdateDTO
                {
                    ID = id,
                    Status = status
                };

                // Log data before sending
                Console.WriteLine($"Sending status update to API: ID={statusUpdate.ID}, Status={statusUpdate.Status}");

                // Send update request using application/json
                var statusJsonContent = new StringContent(
                    JsonSerializer.Serialize(statusUpdate),
                    System.Text.Encoding.UTF8,
                    "application/json");

                var statusUpdateResponse = await _httpClient.PatchAsync($"{_apiUrl}/Trainers/{id}/status", statusJsonContent);
                if (!statusUpdateResponse.IsSuccessStatusCode)
                {
                    var errorContent = await statusUpdateResponse.Content.ReadAsStringAsync();
                    Console.WriteLine($"API error response: {errorContent}");
                    ViewBag.Message = $"Error updating trainer status: {errorContent}";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(IndexTrainer));
                }

                var statusUpdateJson = await statusUpdateResponse.Content.ReadAsStringAsync();
                var statusUpdateApiResponse = JsonSerializer.Deserialize<APIResponse<object>>(statusUpdateJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (statusUpdateApiResponse?.Code != "1000")
                {
                    ViewBag.Message = $"API error when updating status: {statusUpdateApiResponse?.Result?.ToString() ?? "Unknown"}";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(IndexTrainer));
                }

                // Handle account and email notification
                if (trainer.AccountID != 0)
                {
                    var accountResponse = await _httpClient.GetAsync($"{_apiUrl}/Account/GetAccountById/{trainer.AccountID}");
                    if (!accountResponse.IsSuccessStatusCode)
                    {
                        ViewBag.Message = "Associated account not found.";
                        ViewBag.MessageType = "error";
                        return RedirectToAction(nameof(IndexTrainer));
                    }

                    var accountJson = await accountResponse.Content.ReadAsStringAsync();
                    var accountApiResponse = JsonSerializer.Deserialize<APIResponse<AccountCUDTO>>(accountJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (accountApiResponse?.Code != "1000" || accountApiResponse.Result == null)
                    {
                        ViewBag.Message = "Unable to retrieve account information.";
                        ViewBag.MessageType = "error";
                        return RedirectToAction(nameof(IndexTrainer));
                    }

                    var account = accountApiResponse.Result;
                    string userEmail = account.Mail;

                    if (!string.IsNullOrEmpty(userEmail))
                    {
                        try
                        {
                            if (status == "Active" && currentStatus != "Active")
                            {
                                if (account.RoleId != 3)
                                {
                                    var updatedAccount = new AccountCUDTO
                                    {
                                        Id = account.Id,
                                        Fullname = account.Fullname,
                                        Phone = account.Phone,
                                        Mail = account.Mail,
                                        RoleId = 3,
                                        Status = account.Status
                                    };

                                    var accountJsonContent = new StringContent(
                                        JsonSerializer.Serialize(updatedAccount),
                                        System.Text.Encoding.UTF8,
                                        "application/json");

                                    var updateAccountResponse = await _httpClient.PutAsync($"{_apiUrl}/Account/EditPersonal", accountJsonContent);
                                    if (!updateAccountResponse.IsSuccessStatusCode)
                                    {
                                        ViewBag.Message = "Status updated successfully, but failed to update account role.";
                                        ViewBag.MessageType = "warning";
                                    }
                                }

                                var emailSubject = "Congratulations! Your account has been activated";
                                var emailBody = $@"
                <h2>Congratulations on Becoming a Trainer!</h2>
                <p>Hello {account.Fullname},</p>
                <p>Congratulations! Your account has been activated with the <strong>Trainer</strong> role at GymForYou.</p>
                <p>If you have any questions, please contact us via email: <a href='mailto:gymforyou.company@gmail.com'>gymforyou.company@gmail.com</a>.</p>
                <p>Best regards,</p>
                <p>The GymForYou Team</p>
                <p style='margin-bottom: 20px;'>
                    <a href='https://localhost:5001/' style='display: inline-block; padding: 10px 20px; background-color: #007bff; color: #ffffff; text-decoration: none; border-radius: 5px; font-family: Arial, sans-serif;'>Visit GymForYou</a>
                </p>
                <p><em>Note: This is an automated email, please do not reply directly to this email.</em></p>";

                                await SendEmailAsync(userEmail, emailSubject, emailBody);
                            }
                            else if (status == "InActive" && currentStatus == "Active")
                            {
                                var emailSubject = "Notification: Your account has been deactivated";
                                var emailBody = $@"
                <h2>Sorry for the inconvenience!</h2>
                <p>Hello {account.Fullname},</p>
                <p>We regret to inform you that your Trainer account has been deactivated at GymForYou. If you have any questions or need assistance, please contact us via email: <a href='mailto:gymforyou.company@gmail.com'>gymforyou.company@gmail.com</a>.</p>
                <p>Best regards,</p>
                <p>The GymForYou Team</p>
                <p><em>Note: This is an automated email, please do not reply directly to this email.</em></p>";

                                await SendEmailAsync(userEmail, emailSubject, emailBody);
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error sending email: {ex.Message}");
                            ViewBag.Message = "Status updated successfully, but failed to send notification email.";
                            ViewBag.MessageType = "warning";
                        }
                    }
                    else
                    {
                        ViewBag.Message = "Status updated successfully, but unable to send email because the account email does not exist.";
                        ViewBag.MessageType = "warning";
                    }
                }

                ViewBag.Message = status == "InActive" ? "Trainer blocked successfully." : "Trainer activated successfully.";
                ViewBag.MessageType = "success";
                return RedirectToAction(nameof(IndexTrainer));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"System error in ChangeStatus: {ex.Message}");
                ViewBag.Message = "System error: " + ex.Message;
                ViewBag.MessageType = "error";
                return RedirectToAction(nameof(IndexTrainer));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteTrainer(int id)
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
                // Fetch trainer details to get the AccountID
                var trainerResponse = await _httpClient.GetAsync($"{_apiUrl}/Trainers/{id}");
                if (!trainerResponse.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Trainer not found.";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(IndexTrainer));
                }

                var trainerJson = await trainerResponse.Content.ReadAsStringAsync();
                var trainerApiResponse = JsonSerializer.Deserialize<APIResponse<TrainerDTO>>(trainerJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (trainerApiResponse?.Code != "1000")
                {
                    ViewBag.Message = "Trainer not found.";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(IndexTrainer));
                }

                var trainer = trainerApiResponse.Result;
                string userEmail = null;
                int? roleId = null;
                string userFullname = null;

                // Fetch account details to get the email, roleId, and fullname if AccountID exists
                if (trainer.AccountID != 0)
                {
                    var accountResponse = await _httpClient.GetAsync($"{_apiUrl}/Account/GetAccountById/{trainer.AccountID}");
                    if (accountResponse.IsSuccessStatusCode)
                    {
                        var accountJson = await accountResponse.Content.ReadAsStringAsync();
                        var accountApiResponse = JsonSerializer.Deserialize<APIResponse<AccountCUDTO>>(accountJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (accountApiResponse?.Code == "1000" && accountApiResponse.Result != null)
                        {
                            userEmail = accountApiResponse.Result.Mail;
                            roleId = accountApiResponse.Result.RoleId; // Assuming RoleId is a property in AccountCUDTO
                            userFullname = accountApiResponse.Result.Fullname; // Assuming Fullname is a property in AccountCUDTO
                        }
                    }
                }

                // Perform the delete operation
                var response = await _httpClient.DeleteAsync($"{_apiUrl}/Trainers/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Error deleting trainer.";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(IndexTrainer));
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<object>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (apiResponse?.Code != "1000")
                {
                    ViewBag.Message = "Error deleting trainer.";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(IndexTrainer));
                }

                // Fetch account details again to confirm RoleID after deletion
                if (trainer.AccountID != 0)
                {
                    var accountResponseAfterDelete = await _httpClient.GetAsync($"{_apiUrl}/Account/GetAccountById/{trainer.AccountID}");
                    if (accountResponseAfterDelete.IsSuccessStatusCode)
                    {
                        var accountJsonAfterDelete = await accountResponseAfterDelete.Content.ReadAsStringAsync();
                        var accountApiResponseAfterDelete = JsonSerializer.Deserialize<APIResponse<AccountCUDTO>>(accountJsonAfterDelete, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (accountApiResponseAfterDelete?.Code == "1000" && accountApiResponseAfterDelete.Result != null)
                        {
                            roleId = accountApiResponseAfterDelete.Result.RoleId; // Update RoleId after deletion
                        }
                    }
                }

                // Send email notification if email is available
                if (!string.IsNullOrEmpty(userEmail))
                {
                    try
                    {
                        string emailSubject;
                        string emailBody;

                        if (roleId == 2)
                        {
                            emailSubject = "Notification: Your trainer account has been deleted";
                            emailBody = $@"
                <h2>Sorry, you do not meet the requirements to be a Trainer</h2>
                <p>Hello {userFullname ?? "you"},</p>
                <p>We regret to inform you that your trainer account has been deleted from the GymForYou system because you do not meet the requirements to be a Trainer. If you have any questions or need assistance, please contact us via email: <a href='mailto:gymforyou.company@gmail.com'>gymforyou.company@gmail.com</a>.</p>
                <p>Best regards,</p>
                <p>The GymForYou Team</p>
                <p><em>Note: This is an automated email, please do not reply directly to this email.</em></p>";
                        }
                        else
                        {
                            emailSubject = "Notification: Your trainer account has been deleted";
                            emailBody = $@"
                <h2>Notification from GymForYou</h2>
                <p>Hello {userFullname ?? "you"},</p>
                <p>We are notifying you that your trainer account has been deleted from the GymForYou system. If you have any questions or need assistance, please contact us via email: <a href='mailto:gymforyou.company@gmail.com'>gymforyou.company@gmail.com</a>.</p>
                <p>Best regards,</p>
                <p>The GymForYou Team</p>
                <p><em>Note: This is an automated email, please do not reply directly to this email.</em></p>";
                        }

                        await SendEmailAsync(userEmail, emailSubject, emailBody);
                    }
                    catch (Exception ex)
                    {
                        ViewBag.Message = "Trainer deleted successfully, but failed to send notification email.";
                        ViewBag.MessageType = "warning";
                    }
                }

                ViewBag.Message = "Trainer deleted successfully.";
                ViewBag.MessageType = "success";
                return RedirectToAction(nameof(IndexTrainer));
            }
            catch (Exception ex)
            {
                ViewBag.Message = "System error: " + ex.Message;
                ViewBag.MessageType = "error";
                return RedirectToAction(nameof(IndexTrainer));
            }
        }

        private async Task SendEmailAsync(string toEmail, string subject, string htmlBody)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("GymForYou", "gymforyou.company@gmail.com"));
            message.To.Add(new MailboxAddress("", toEmail));
            message.Subject = subject;

            var bodyBuilder = new BodyBuilder { HtmlBody = htmlBody };
            message.Body = bodyBuilder.ToMessageBody();

            using (var client = new MailKit.Net.Smtp.SmtpClient())
            {
                await client.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
                await client.AuthenticateAsync("gymforyou.company@gmail.com", "fwcr wpsk ustx bwhl");
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
        }

        [HttpGet]
        [Route("Details/{id}")]
        public async Task<IActionResult> Details(int id)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            var role = HttpContext.Session.GetString("RoleID");
            if (role != "1")
            {
                return View("~/Views/Error/ErrorPage.cshtml");
            }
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

                return View("~/Views/Admin/Dashboard/Details.cshtml", trainer);
            }
            catch (Exception ex)
            {
                ViewBag.Message = "System error: " + ex.Message;
                ViewBag.MessageType = "error";
                return View(new TrainerDTO());
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetTrainerHistory(int page = 1)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            var role = HttpContext.Session.GetString("RoleID");
            if (role != "1")
            {
                return View("~/Views/Error/ErrorPage.cshtml");
            }

            try
            {
                // Số item mỗi trang
                int pageSize = 10;

                // Call API to retrieve all trainer history
                var response = await _httpClient.GetAsync($"{_apiUrl}/TrainerHistory");
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "No trainer history found.";
                    ViewBag.MessageType = "error";
                    return View("~/Views/Admin/Dashboard/GetTrainerHistory.cshtml", new List<TrainerHistoryDTO>());
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<List<TrainerHistoryDTO>>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiResponse?.Code != "1000")
                {
                    ViewBag.Message = "API error: " + (apiResponse?.Result?.ToString() ?? "Unknown");
                    ViewBag.MessageType = "error";
                    return View("~/Views/Admin/Dashboard/GetTrainerHistory.cshtml", new List<TrainerHistoryDTO>());
                }

                var history = apiResponse.Result ?? new List<TrainerHistoryDTO>();

                // Sắp xếp theo ChangeDate giảm dần
                history = history.OrderByDescending(h => h.ChangeDate).ToList();

                // Tính toán phân trang
                int totalItems = history.Count;
                int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

                // Lấy dữ liệu cho trang hiện tại
                var pagedHistory = history
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                // Truyền thông tin phân trang sang View
                ViewBag.CurrentPage = page;
                ViewBag.TotalPages = totalPages;

                return View("~/Views/Admin/Dashboard/GetTrainerHistory.cshtml", pagedHistory);
            }
            catch (Exception ex)
            {
                ViewBag.Message = "System error: " + ex.Message;
                ViewBag.MessageType = "error";
                return View("~/Views/Admin/Dashboard/GetTrainerHistory.cshtml", new List<TrainerHistoryDTO>());
            }
        }

        [HttpPost]
        [Route("Trainer/ApplyChange")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApplyChange(int trainerId, [FromForm] TrainerFormDTO trainerData, int trainerHistoryId)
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
                if (trainerData == null || trainerData.ID != trainerId)
                {
                    return Json(new { Result = "Invalid data or ID mismatch." });
                }

                // Basic validation
                if (string.IsNullOrEmpty(trainerData.Name))
                {
                    return Json(new { Result = "Trainer name cannot be empty." });
                }

                if (string.IsNullOrEmpty(trainerData.CategoryPT))
                {
                    return Json(new { Result = "Trainer category cannot be empty." });
                }
                if (string.IsNullOrEmpty(trainerData.Status) || !new[] { "Active", "InActive" }.Contains(trainerData.Status))
                {
                    return Json(new { Result = "Status must be 'Active' or 'InActive'." });
                }
                if (trainerData.Height < 100 || trainerData.Height > 250)
                {
                    return Json(new { Result = "Height must be between 100 and 250 cm." });
                }
                if (trainerData.Weight < 40 || trainerData.Weight > 200)
                {
                    return Json(new { Result = "Weight must be between 40 and 200 kg." });
                }
                if (trainerData.Achievements == null || !trainerData.Achievements.Any())
                {
                    return Json(new { Result = "Achievements cannot be empty." });
                }

                // Fetch history record from API
                var historyResponse = await _httpClient.GetAsync($"{_apiUrl}/TrainerHistory/GetById/{trainerHistoryId}");
                if (!historyResponse.IsSuccessStatusCode)
                {
                    var errorContent = await historyResponse.Content.ReadAsStringAsync();
                    Console.WriteLine($"Error fetching history: {errorContent}");
                    return Json(new { Result = $"Unable to retrieve history record (ID: {trainerHistoryId}). Error code: {historyResponse.StatusCode}" });
                }

                var historyJson = await historyResponse.Content.ReadAsStringAsync();
                var historyApiResponse = JsonSerializer.Deserialize<APIResponse<TrainerHistoryDTO>>(historyJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (historyApiResponse?.Code != "1000" || historyApiResponse.Result == null)
                {
                    return Json(new { Result = $"API error when retrieving history record: {historyApiResponse?.Result?.ToString() ?? "Unknown"}" });
                }

                var history = historyApiResponse.Result;
                TrainerDTO oldTrainer = null;
                try
                {
                    oldTrainer = JsonSerializer.Deserialize<TrainerDTO>(history.OldData, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error deserializing OldData: {ex.Message}");
                    return Json(new { Result = "Invalid old data." });
                }

                // Send data via API
                var multiContent = new MultipartFormDataContent
        {
            { new StringContent(trainerData.ID.ToString()), "ID" },
            { new StringContent(trainerData.Name ?? ""), "Name" },
            { new StringContent(trainerData.Experience ?? "0"), "Experience" },
            { new StringContent(trainerData.CategoryPT ?? ""), "CategoryPT" },
            { new StringContent(trainerData.Status ?? ""), "Status" },
            { new StringContent(trainerData.Bio ?? ""), "Bio" },
            { new StringContent(trainerData.Height.ToString()), "Height" },
            { new StringContent(trainerData.Weight.ToString()), "Weight" },
            { new StringContent(JsonSerializer.Serialize(trainerData.Achievements ?? new List<string>())), "Achievements" },
            { new StringContent(trainerData.AccountID.ToString()), "AccountID" }
        };

                // Ensure AvatarUrl is sent
                if (!string.IsNullOrEmpty(trainerData.AvatarUrl))
                {
                    Console.WriteLine($"Sending AvatarUrl: {trainerData.AvatarUrl}");
                    multiContent.Add(new StringContent(trainerData.AvatarUrl), "AvatarUrl");
                }
                else if (!string.IsNullOrEmpty(oldTrainer?.AvatarUrl))
                {
                    Console.WriteLine($"Sending oldTrainer AvatarUrl: {oldTrainer.AvatarUrl}");
                    multiContent.Add(new StringContent(oldTrainer.AvatarUrl), "AvatarUrl");
                }
                else
                {
                    return Json(new { Result = "No valid AvatarUrl provided." });
                }

                var response = await _httpClient.PostAsync($"{_apiUrl}/Trainers/ApplyChange?trainerId={trainerId}&trainerHistoryId={trainerHistoryId}", multiContent);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Error Details: {errorContent}");
                    return Json(new { Result = $"API error during update: {errorContent} (Error code: {response.StatusCode})" });
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<object>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (apiResponse?.Code != "1000")
                {
                    return Json(new { Result = $"API error: {apiResponse?.Result?.ToString() ?? "Unknown"}" });
                }

                var updatedResponse = await _httpClient.GetAsync($"{_apiUrl}/Trainers/{trainerId}");
                if (updatedResponse.IsSuccessStatusCode)
                {
                    var updatedJson = await updatedResponse.Content.ReadAsStringAsync();
                    var updatedApiResponse = JsonSerializer.Deserialize<APIResponse<TrainerDTO>>(updatedJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (updatedApiResponse?.Code == "1000" && updatedApiResponse.Result != null)
                    {
                        var trainerUpdate = new TrainerUpdateDTO
                        {
                            ID = updatedApiResponse.Result.ID,
                            Name = updatedApiResponse.Result.Name,
                            Experience = updatedApiResponse.Result.Experience,
                            CategoryPT = updatedApiResponse.Result.CategoryPT,
                            Status = updatedApiResponse.Result.Status,
                            Bio = updatedApiResponse.Result.Bio,
                            Height = updatedApiResponse.Result.Height,
                            Weight = updatedApiResponse.Result.Weight,
                            Achievements = updatedApiResponse.Result.Achievements,
                            AccountID = updatedApiResponse.Result.AccountID,
                            AvatarUrl = updatedApiResponse.Result.AvatarUrl
                        };
                        if (oldTrainer?.AccountID != 0)
                        {
                            var accountResponse = await _httpClient.GetAsync($"{_apiUrl}/Account/GetAccountById/{oldTrainer.AccountID}");
                            if (accountResponse.IsSuccessStatusCode)
                            {
                                var accountJson = await accountResponse.Content.ReadAsStringAsync();
                                var accountApiResponse = JsonSerializer.Deserialize<APIResponse<AccountDTO>>(accountJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                                if (accountApiResponse?.Code == "1000" && !string.IsNullOrEmpty(accountApiResponse.Result?.Mail))
                                {
                                    await SendEditNotificationEmail(oldTrainer, trainerUpdate);
                                }
                            }
                        }
                    }
                }

                var deleteResponse = await _httpClient.DeleteAsync($"{_apiUrl}/TrainerHistory/Delete/{trainerHistoryId}");
                if (!deleteResponse.IsSuccessStatusCode)
                {
                    var errorContent = await deleteResponse.Content.ReadAsStringAsync();
                    Console.WriteLine($"Error deleting history: {errorContent}");
                    return Json(new { Result = $"API error when deleting history record (ID: {trainerHistoryId}): {errorContent}" });
                }

                return RedirectToAction(nameof(GetTrainerHistory));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ApplyChange: {ex.Message}\nStackTrace: {ex.StackTrace}");
                return Json(new { Result = $"System error: {ex.Message} (Contact admin for support)" });
            }
        }

        private string ConvertExperienceToYears(string experience)
        {
            if (string.IsNullOrEmpty(experience)) return "0";
            var parts = experience.Split(' ');
            if (parts.Length > 0 && int.TryParse(parts[0], out int years))
            {
                return years.ToString();
            }
            return "0";
        }

        [HttpPost]
        [Route("Trainer/RejectChange")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectChange(int trainerId, [FromForm] TrainerDTO trainerData, int trainerHistoryId)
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
                if (trainerData == null || trainerData.ID != trainerId)
                {
                    return Json(new { Result = "Invalid data or ID mismatch." });
                }

                // Basic validation
                if (string.IsNullOrEmpty(trainerData.Name))
                {
                    return Json(new { Result = "Trainer name cannot be empty." });
                }
                if (string.IsNullOrEmpty(trainerData.CategoryPT))
                {
                    return Json(new { Result = "Trainer category cannot be empty." });
                }
                if (string.IsNullOrEmpty(trainerData.Status) || !new[] { "Active", "InActive" }.Contains(trainerData.Status))
                {
                    return Json(new { Result = "Status must be 'Active' or 'InActive'." });
                }
                if (trainerData.Height < 100 || trainerData.Height > 250)
                {
                    return Json(new { Result = "Height must be between 100 and 250 cm." });
                }
                if (trainerData.Weight < 40 || trainerData.Weight > 200)
                {
                    return Json(new { Result = "Weight must be between 40 and 200 kg." });
                }
                if (trainerData.Achievements == null || !trainerData.Achievements.Any())
                {
                    return Json(new { Result = "Achievements cannot be empty." });
                }

                // Fetch current trainer data from API to check current AvatarUrl
                var currentTrainerResponse = await _httpClient.GetAsync($"{_apiUrl}/Trainers/{trainerId}");
                if (!currentTrainerResponse.IsSuccessStatusCode)
                {
                    var errorContent = await currentTrainerResponse.Content.ReadAsStringAsync();
                    return Json(new { Result = $"Unable to retrieve current trainer information (ID: {trainerId}). Error code: {currentTrainerResponse.StatusCode}" });
                }

                var currentTrainerJson = await currentTrainerResponse.Content.ReadAsStringAsync();
                var currentTrainerApiResponse = JsonSerializer.Deserialize<APIResponse<TrainerDTO>>(currentTrainerJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (currentTrainerApiResponse?.Code != "1000" || currentTrainerApiResponse.Result == null)
                {
                    return Json(new { Result = $"API error when retrieving trainer information: {currentTrainerApiResponse?.Result?.ToString() ?? "Unknown"}" });
                }

                var currentTrainer = currentTrainerApiResponse.Result;

                // Prepare OldData from trainerData (form data)
                var oldTrainer = new TrainerDTO
                {
                    ID = trainerData.ID,
                    Name = trainerData.Name,
                    Experience = trainerData.Experience,
                    CategoryPT = trainerData.CategoryPT,
                    Status = trainerData.Status,
                    Bio = trainerData.Bio,
                    Height = trainerData.Height,
                    Weight = trainerData.Weight,
                    Achievements = trainerData.Achievements ?? new List<string>(),
                    AccountID = trainerData.AccountID,
                    AvatarUrl = trainerData.AvatarUrl
                };

                // Handle restoration of old avatar file
                if (!string.IsNullOrEmpty(oldTrainer.AvatarUrl) && !string.Equals(currentTrainer.AvatarUrl, oldTrainer.AvatarUrl, StringComparison.OrdinalIgnoreCase))
                {
                    var basePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "users");
                    var oldFileName = Path.GetFileName(oldTrainer.AvatarUrl);
                    var oldFullPath = Path.Combine(basePath, oldFileName);
                    var newFileName = Path.GetFileName(currentTrainer.AvatarUrl);
                    var newFullPath = Path.Combine(basePath, newFileName);

                    // Delete new avatar file if it exists
                    if (System.IO.File.Exists(newFullPath))
                    {
                        System.IO.File.Delete(newFullPath);
                        Console.WriteLine($"Deleted new avatar file: {newFullPath}");
                    }

                    // Copy old avatar file if it exists
                    if (System.IO.File.Exists(oldFullPath))
                    {
                        System.IO.File.Copy(oldFullPath, Path.Combine(basePath, oldFileName), true);
                        Console.WriteLine($"Restored old avatar file: {oldFullPath}");
                    }
                    else
                    {
                        // Use default avatar if old file does not exist
                        var defaultAvatarPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "users", "default-avatar.jpg");
                        var defaultFileName = "default-avatar.jpg";
                        if (System.IO.File.Exists(defaultAvatarPath))
                        {
                            System.IO.File.Copy(defaultAvatarPath, Path.Combine(basePath, defaultFileName), true);
                            oldTrainer.AvatarUrl = $"/images/users/{defaultFileName}";
                            Console.WriteLine($"Used default avatar: {defaultAvatarPath}");
                        }
                        else
                        {
                            Console.WriteLine("Default avatar not found.");
                        }
                    }
                }

                // Convert OldData to JSON string
                var oldDataJson = JsonSerializer.Serialize(oldTrainer);

                // Prepare data as multipart/form-data
                var multiContent = new MultipartFormDataContent
        {
            { new StringContent(oldDataJson), "OldData" }
        };

                // Call API to restore Trainer
                var response = await _httpClient.PostAsync($"{_apiUrl}/Trainers/RejectChange?trainerId={trainerId}&trainerHistoryId={trainerHistoryId}", multiContent);
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Error Details: {errorContent}");
                    return Json(new { Result = $"API error during restore: {errorContent} (Error code: {response.StatusCode})" });
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<object>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (apiResponse?.Code != "1000")
                {
                    return Json(new { Result = $"API error: {apiResponse?.Result?.ToString() ?? "Unknown"}" });
                }

                // Send email notification if valid email exists
                if (oldTrainer.AccountID != 0)
                {
                    var accountResponse = await _httpClient.GetAsync($"{_apiUrl}/Account/GetAccountById/{oldTrainer.AccountID}");
                    if (accountResponse.IsSuccessStatusCode)
                    {
                        var accountJson = await accountResponse.Content.ReadAsStringAsync();
                        var accountApiResponse = JsonSerializer.Deserialize<APIResponse<AccountDTO>>(accountJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (accountApiResponse?.Code == "1000" && !string.IsNullOrEmpty(accountApiResponse.Result?.Mail))
                        {
                            await SendEditRejectionEmail(oldTrainer, new TrainerUpdateDTO
                            {
                                ID = oldTrainer.ID,
                                Name = oldTrainer.Name,
                                Experience = oldTrainer.Experience,
                                CategoryPT = oldTrainer.CategoryPT,
                                Status = oldTrainer.Status,
                                Bio = oldTrainer.Bio,
                                Height = oldTrainer.Height,
                                Weight = oldTrainer.Weight,
                                Achievements = oldTrainer.Achievements ?? new List<string>(),
                                AccountID = oldTrainer.AccountID,
                                AvatarUrl = oldTrainer.AvatarUrl
                            });
                        }
                    }
                }

                // Delete history record
                var deleteResponse = await _httpClient.DeleteAsync($"{_apiUrl}/TrainerHistory/Delete/{trainerHistoryId}");
                if (!deleteResponse.IsSuccessStatusCode)
                {
                    var errorContent = await deleteResponse.Content.ReadAsStringAsync();
                    Console.WriteLine($"Error deleting history: {errorContent}");
                    return Json(new { Result = $"API error when deleting history record (ID: {trainerHistoryId}): {errorContent}" });
                }

                return RedirectToAction(nameof(GetTrainerHistory));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in RejectChange: {ex.Message}\nStackTrace: {ex.StackTrace}");
                return Json(new { Result = $"System error: {ex.Message} (Contact admin for support)" });
            }
        }

        [HttpPost]
        [Route("Trainer/DeleteTrainerHistory")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteTrainerHistory(int trainerHistoryId)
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
                // Delete history record based on trainerHistoryId
                var deleteResponse = await _httpClient.DeleteAsync($"{_apiUrl}/TrainerHistory/Delete/{trainerHistoryId}");
                if (!deleteResponse.IsSuccessStatusCode)
                {
                    var errorContent = await deleteResponse.Content.ReadAsStringAsync();
                    ViewBag.Message = $"API error when deleting history record (ID: {trainerHistoryId}): {errorContent} (Error code: {deleteResponse.StatusCode})";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(GetTrainerHistory));
                }

                var deleteJson = await deleteResponse.Content.ReadAsStringAsync();
                var deleteApiResponse = JsonSerializer.Deserialize<APIResponse<object>>(deleteJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (deleteApiResponse?.Code != "1000")
                {
                    ViewBag.Message = $"API error when deleting history record: {deleteApiResponse?.Result?.ToString() ?? "Unknown"}";
                    ViewBag.MessageType = "error";
                    return RedirectToAction(nameof(GetTrainerHistory));
                }

                ViewBag.Message = $"History record (ID: {trainerHistoryId}) deleted successfully!";
                ViewBag.MessageType = "success";
                return RedirectToAction(nameof(GetTrainerHistory));
            }
            catch (Exception ex)
            {
                ViewBag.Message = $"System error when deleting history record: {ex.Message}";
                ViewBag.MessageType = "error";
                return RedirectToAction(nameof(GetTrainerHistory));
            }
        }

        private async Task SendEditNotificationEmail(TrainerDTO oldTrainer, TrainerUpdateDTO trainerUpdate)
        {
            try
            {
                // Fetch trainer's email from AccountID
                string trainerEmail = "unknown@example.com"; // Default if not found
                if (oldTrainer.AccountID != 0)
                {
                    var accountResponse = await _httpClient.GetAsync($"{_apiUrl}/Account/GetAccountById/{oldTrainer.AccountID}");
                    if (accountResponse.IsSuccessStatusCode)
                    {
                        var accountJson = await accountResponse.Content.ReadAsStringAsync();
                        var accountApiResponse = JsonSerializer.Deserialize<APIResponse<AccountDTO>>(accountJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (accountApiResponse?.Code == "1000" && accountApiResponse.Result != null)
                        {
                            trainerEmail = accountApiResponse.Result.Mail ?? trainerEmail;
                        }
                    }
                }

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("GymForYou GFY", "gymforyou.company@gmail.com"));
                message.To.Add(new MailboxAddress("GymForYou Trainer", trainerEmail));
                message.Subject = "Notification: Your trainer information has been updated";

                var bodyBuilder = new BodyBuilder();
                bodyBuilder.HtmlBody = $@"
            <h2 style='color: #343a40;'>Trainer Information Updated</h2>
            <p>Hello {oldTrainer.Name},</p>
            <p>Your information has been updated by the administrator.</p>
            <h3 style='color: #343a40;'>Comparison of Old and New Data</h3>
            <table style='border-collapse: collapse; width: 100%; max-width: 600px; font-family: Arial, sans-serif;'>
            <tr style='background-color: #f8f9fa;'>
                <th style='border: 1px solid #dee2e6; padding: 8px; text-align: left;'>Attribute</th>
                <th style='border: 1px solid #dee2e6; padding: 8px; text-align: left;'>Old Data</th>
                <th style='border: 1px solid #dee2e6; padding: 8px; text-align: left;'>New Data</th>
            </tr>
            <tr>
                <td style='border: 1px solid #dee2e6; padding: 8px;'>Name</td>
                <td style='border: 1px solid #dee2e6; padding: 8px;'>{oldTrainer.Name}</td>
                <td style='border: 1px solid #dee2e6; padding: 8px;'>{trainerUpdate.Name}</td>
            </tr>
            <tr>
                <td style='border: 1px solid #dee2e6; padding: 8px;'>Experience</td>
                <td style='border: 1px solid #dee2e6; padding: 8px;'>{oldTrainer.Experience}</td>
                <td style='border: 1px solid #dee2e6; padding: 8px;'>{trainerUpdate.Experience}</td>
            </tr>
            <tr>
                <td style='border: 1px solid #dee2e6; padding: 8px;'>Trainer Category</td>
                <td style='border: 1px solid #dee2e6; padding: 8px;'>{oldTrainer.CategoryPT}</td>
                <td style='border: 1px solid #dee2e6; padding: 8px;'>{trainerUpdate.CategoryPT}</td>
            </tr>
            <tr>
                <td style='border: 1px solid #dee2e6; padding: 8px;'>Biography</td>
                <td style='border: 1px solid #dee2e6; padding: 8px;'>{oldTrainer.Bio}</td>
                <td style='border: 1px solid #dee2e6; padding: 8px;'>{trainerUpdate.Bio}</td>
            </tr>
            <tr>
                <td style='border: 1px solid #dee2e6; padding: 8px;'>Height</td>
                <td style='border: 1px solid #dee2e6; padding: 8px;'>{oldTrainer.Height} cm</td>
                <td style='border: 1px solid #dee2e6; padding: 8px;'>{trainerUpdate.Height} cm</td>
            </tr>
            <tr>
                <td style='border: 1px solid #dee2e6; padding: 8px;'>Weight</td>
                <td style='border: 1px solid #dee2e6; padding: 8px;'>{oldTrainer.Weight} kg</td>
                <td style='border: 1px solid #dee2e6; padding: 8px;'>{trainerUpdate.Weight} kg</td>
            </tr>
            <tr>
                <td style='border: 1px solid #dee2e6; padding: 8px;'>Achievements</td>
                <td style='border: 1px solid #dee2e6; padding: 8px;'>
                    <ul style='margin: 0; padding-left: 20px;'>
                        {(oldTrainer.Achievements?.Any() == true ? string.Join("", oldTrainer.Achievements.Select(a => $"<li>{a}</li>")) : "<li>No achievements</li>")}
                    </ul>
                </td>
                <td style='border: 1px solid #dee2e6; padding: 8px;'>
                    <ul style='margin: 0; padding-left: 20px;'>
                        {(trainerUpdate.Achievements?.Any() == true ? string.Join("", trainerUpdate.Achievements.Select(a => $"<li>{a}</li>")) : "<li>No achievements</li>")}
                    </ul>
                </td>
            </tr>
            </table>
            <p style='margin-top: 20px;'>If you have any questions, please contact us via email: <a href='mailto:gymforyou.company@gmail.com'>gymforyou.company@gmail.com</a>.</p>
            <p style='margin-bottom: 20px;'>
                <a href='https://localhost:5001/' style='display: inline-block; padding: 10px 20px; background-color: #007bff; color: #ffffff; text-decoration: none; border-radius: 5px; font-family: Arial, sans-serif;'>Visit GymForYou</a>
            </p>
            <p>Best regards,<br>The GymForYou Team</p>
            <p><em>Note: This is an automated email, please do not reply directly to this email.</em></p>";

                message.Body = bodyBuilder.ToMessageBody();

                using (var client = new SmtpClient())
                {
                    await client.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
                    await client.AuthenticateAsync("gymforyou.company@gmail.com", "fwcr wpsk ustx bwhl"); // App password
                    await client.SendAsync(message);
                    await client.DisconnectAsync(true);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending edit notification email: {ex.Message}");
            }
        }

        private async Task SendEditRejectionEmail(TrainerDTO trainer, TrainerUpdateDTO trainerUpdate)
        {
            try
            {
                // Fetch trainer's email from AccountID
                string trainerEmail = "unknown@example.com";
                if (trainer.AccountID != 0)
                {
                    var accountResponse = await _httpClient.GetAsync($"{_apiUrl}/Account/GetAccountById/{trainer.AccountID}");
                    if (accountResponse.IsSuccessStatusCode)
                    {
                        var accountJson = await accountResponse.Content.ReadAsStringAsync();
                        var accountApiResponse = JsonSerializer.Deserialize<APIResponse<AccountDTO>>(accountJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (accountApiResponse?.Code == "1000" && accountApiResponse.Result != null)
                        {
                            trainerEmail = accountApiResponse.Result.Mail ?? trainerEmail;
                        }
                    }
                }

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("GymForYou GFY", "gymforyou.company@gmail.com"));
                message.To.Add(new MailboxAddress(trainer.Name ?? "Trainer", trainerEmail));
                message.Subject = "Notification: Your request to edit information has been rejected";

                var bodyBuilder = new BodyBuilder();
                bodyBuilder.HtmlBody = $@"
            <h2 style='color: #dc3545;'>Edit Request Rejected</h2>
            <p>Hello {trainer.Name},</p>
            <p>We regret to inform you that your request to update your information has been rejected by the administrator.</p>
            <p>You can review your information and resubmit an edit request if necessary.</p>
            <p>If you have any questions, please contact us via email: <a href='mailto:gymforyou.company@gmail.com'>gymforyou.company@gmail.com</a>.</p>
            <p style='margin-bottom: 20px;'>
                <a href='https://localhost:5001/' style='display: inline-block; padding: 10px 20px; background-color: #dc3545; color: #ffffff; text-decoration: none; border-radius: 5px; font-family: Arial, sans-serif;'>Visit GymForYou</a>
            </p>
            <p>Best regards,<br>The GymForYou Team</p>
            <p><em>Note: This is an automated email, please do not reply directly to this email.</em></p>";

                message.Body = bodyBuilder.ToMessageBody();

                using (var client = new SmtpClient())
                {
                    await client.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
                    await client.AuthenticateAsync("gymforyou.company@gmail.com", "fwcr wpsk ustx bwhl");
                    await client.SendAsync(message);
                    await client.DisconnectAsync(true);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending rejection email: {ex.Message}");
            }
        }

        public async Task<IActionResult> ListApproveAdmin()
        {
            var response = await _httpClient.GetAsync($"{_apiUrl}/Account/GetAll");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Message"] = "Can't get List Admin";
                return View(new List<AccountDTO>());
            }

            var json = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<APIResponse<IEnumerable<AccountDTO>>>(
                json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            var accounts = apiResponse?.Result?
                .Where(a => a.RoleName == "Admin" && a.Status == "Active")
                .ToList() ?? new List<AccountDTO>();

            return View("~/Views/Admin/Dashboard/ListApproveAdmin.cshtml", accounts);
        }



        [HttpPost]
        public async Task<IActionResult> ApproveCustomer(int id)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            //var token = HttpContext.Session.GetString("JWTToken");

            if (string.IsNullOrEmpty(token))
                return RedirectToAction("Login", "Authentication");

            var request = new HttpRequestMessage(HttpMethod.Put, $"{_apiUrl}/Account/ChangeRoleAdmin/{id}");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<string>>(
                    json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                if (apiResponse?.Code == "1000")
                {
                    TempData["Message"] = "✔️ Approved successfully!";
                    TempData["MessageType"] = "success";
                }
                else
                {
                    TempData["Message"] = $"❌ Error: {apiResponse?.Result}";
                    TempData["MessageType"] = "danger";
                }
            }
            else
            {
                TempData["Message"] = "❌ System error when sending the request.";
                TempData["MessageType"] = "danger";
            }

            return RedirectToAction("ListApproveAdmin");
        }






        //---------------Admin Dashboard---------------------//



    }
}
