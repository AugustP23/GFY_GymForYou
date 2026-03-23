
using ClosedXML.Excel;
using GFY_GymForYou.HttpResponse;
using GFY_GymForYou.Models;
using GFY_GymForYou.Models.DTOs;

using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace GFY_GymForYou.Controllers.Trainers
{
    public class DashboardTrainerController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl;

        public DashboardTrainerController(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiUrl = configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5214/apigateway";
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
                var trainerID = HttpContext.Session.GetString("TrainerID");
                ViewBag.TrainerId = trainerID;

                // Get trainer avatar URL
                string avatarUrl = Url.Content("~/images/default-trainer.jpg"); // Default avatar image
                if (!string.IsNullOrEmpty(trainerID))
                {
                    var trainerResponse = await _httpClient.GetAsync($"{_apiUrl}/Trainers/{trainerID}");
                    if (trainerResponse.IsSuccessStatusCode)
                    {
                        var trainerJson = await trainerResponse.Content.ReadAsStringAsync();
                        var trainerApiResponse = JsonSerializer.Deserialize<APIResponse<TrainerDTO>>(trainerJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                        if (trainerApiResponse?.Code == "1000" && trainerApiResponse.Result != null)
                        {
                            var trainer = trainerApiResponse.Result;
                            if (!string.IsNullOrEmpty(trainer.AvatarUrl))
                            {
                                avatarUrl = trainer.AvatarUrl.StartsWith("http")
                                    ? trainer.AvatarUrl
                                    : $"http://localhost:5002/{trainer.AvatarUrl.TrimStart('/')}";
                            }
                        }
                    }
                }
                ViewBag.TrainerAvatar = avatarUrl;

                // Get the number of users who have registered for this trainer
                var response = await _httpClient.GetAsync($"{_apiUrl}/Surprise/{trainerID}/usercount");
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Unable to retrieve user count.";
                    ViewBag.MessageType = "error";
                    return View();
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<int>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                int surpriseCount = apiResponse?.Result ?? 0;
                ViewBag.SurpriseCount = surpriseCount;

                // Get counts of new and old registrations
                var regRes = await _httpClient.GetAsync($"{_apiUrl}/Surprise/registration-counts?trainerPTID={trainerID}");
                var regJson = await regRes.Content.ReadAsStringAsync();
                var regData = JsonSerializer.Deserialize<APIResponse<RegistrationCountsDTO>>(regJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                ViewBag.NewRegistrations = regData?.Result?.NewRegistrations ?? 0;
                ViewBag.OldRegistrations = regData?.Result?.OldRegistrations ?? 0;

                // Get list of users with status = Pending
                var pendingRes = await _httpClient.GetAsync($"{_apiUrl}/Surprise/{trainerID}/accounts-by-status?status=Pending");
                var likedRes = await _httpClient.GetAsync($"{_apiUrl}/Surprise/{trainerID}/accounts-by-status?status=Liked");

                if (pendingRes.IsSuccessStatusCode)
                {
                    var pendingJson = await pendingRes.Content.ReadAsStringAsync();
                    var pendingApiResponse = JsonSerializer.Deserialize<APIResponse<List<SurpriseDto>>>(pendingJson, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    ViewBag.PendingAccounts = pendingApiResponse?.Result ?? new List<SurpriseDto>();
                }
                else
                {
                    ViewBag.PendingAccounts = new List<SurpriseDto>();
                    ViewBag.Message = "Unable to retrieve list of pending accounts.";
                    ViewBag.MessageType = "error";
                }

                // Get total revenue from paid and active bookings
                var totalPriceResponse = await _httpClient.GetAsync($"{_apiUrl}/BookingPayment/GetTotalPriceByPaidAndActive?trainerId={trainerID}");
                totalPriceResponse.EnsureSuccessStatusCode();
                var totalPriceJson = await totalPriceResponse.Content.ReadAsStringAsync();
                var totalPriceResult = JsonSerializer.Deserialize<APIResponse<decimal>>(totalPriceJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                ViewBag.TotalRevenue = totalPriceResult?.Code == "1000" ? totalPriceResult.Result : 0m;

                if (totalPriceResult == null || totalPriceResult.Code != "1000")
                {
                    ViewBag.Error = (string.IsNullOrEmpty(ViewBag.Error) ? "" : ViewBag.Error + " ") + "Unable to retrieve total revenue from VIP packages.";
                    ViewBag.TotalRevenue = 0m;
                }
                else
                {
                    ViewBag.TotalRevenue = totalPriceResult.Result;
                }

                if (likedRes.IsSuccessStatusCode)
                {
                    var likedJson = await likedRes.Content.ReadAsStringAsync();
                    var likedApiResponse = JsonSerializer.Deserialize<APIResponse<List<SurpriseDto>>>(likedJson, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    ViewBag.SurpriseAccounts = likedApiResponse?.Result ?? new List<SurpriseDto>();
                }
                else
                {
                    ViewBag.SurpriseAccounts = new List<SurpriseDto>();
                    ViewBag.Message = "Unable to retrieve list of approved accounts.";
                    ViewBag.MessageType = "error";
                }

                Console.WriteLine("SurpriseCount is set to: " + surpriseCount);

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Message = "System error: " + ex.Message;
                ViewBag.MessageType = "error";
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            var response = await _httpClient.PostAsync($"{_apiUrl}/Surprise/{id}/approve", null);


            if (!response.IsSuccessStatusCode)
            {
                TempData["Message"] = "Không thể duyệt người dùng.";
                TempData["MessageType"] = "error";
            }
            else
            {
                TempData["Message"] = "Duyệt người dùng thành công.";
                TempData["MessageType"] = "success";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Reject(int id)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            var response = await _httpClient.DeleteAsync($"{_apiUrl}/Surprise/{id}");


            if (!response.IsSuccessStatusCode)
            {
                TempData["Message"] = "Không thể từ chối người dùng.";
                TempData["MessageType"] = "error";
            }
            else
            {
                TempData["Message"] = "Đã từ chối và xoá người dùng khỏi hệ thống.";
                TempData["MessageType"] = "success";
            }

            return RedirectToAction("Index");

        }

        //Earning 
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

            var trainerID = HttpContext.Session.GetString("TrainerID");

            if (string.IsNullOrEmpty(trainerID) || !int.TryParse(trainerID, out int trainerId))
            {
                ViewBag.Error = "Invalid Trainer ID";
                ViewBag.Year = year == 0 ? DateTime.Now.Year : year;
                ViewBag.Month = month == 0 ? DateTime.Now.Month : month;
                ViewBag.MonthlyEarnings = new Dictionary<int, double>();
                ViewBag.TotalEarningsByYear = 0.0;
                ViewBag.TotalRevenue = 0m;
                ViewBag.DailyEarnings = new List<DailyEarningResponseDTO>();
                ViewBag.CurrentMonthEarnings = 0.0;
                return View("~/Views/DashboardTrainer/Earning.cshtml");
            }

            ViewBag.TrainerId = trainerID;

            try
            {
                // Get trainer avatar URL
                string avatarUrl = Url.Content("~/images/default-trainer.jpg"); // Default avatar image
                var trainerResponse = await _httpClient.GetAsync($"{_apiUrl}/Trainers/{trainerID}");
                if (trainerResponse.IsSuccessStatusCode)
                {
                    var trainerJson = await trainerResponse.Content.ReadAsStringAsync();
                    var trainerApiResponse = JsonSerializer.Deserialize<APIResponse<TrainerDTO>>(trainerJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (trainerApiResponse?.Code == "1000" && trainerApiResponse.Result != null)
                    {
                        var trainer = trainerApiResponse.Result;
                        if (!string.IsNullOrEmpty(trainer.AvatarUrl))
                        {
                            avatarUrl = trainer.AvatarUrl.StartsWith("http")
                                ? trainer.AvatarUrl
                                : $"http://localhost:5002/{trainer.AvatarUrl.TrimStart('/')}";
                        }
                    }
                }
                ViewBag.TrainerAvatar = avatarUrl;

                if (year == 0) year = DateTime.Now.Year;
                if (month == 0) month = DateTime.Now.Month;

                var monthlyEarnings = new Dictionary<int, double>();

                for (int m = 1; m <= 12; m++)
                {
                    var response = await _httpClient.GetAsync($"{_apiUrl}/BookingPayment/GetTotalMonthEarning?year={year}&month={m}&trainerId={trainerId}");
                    response.EnsureSuccessStatusCode();
                    var json = await response.Content.ReadAsStringAsync();
                    var result = JsonSerializer.Deserialize<APIResponse<double>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (result == null || result.Code != "1000")
                    {
                        monthlyEarnings[m] = 0.0;
                        ViewBag.Error += $" Could not retrieve revenue for month {m}/{year}.";
                    }
                    else
                    {
                        monthlyEarnings[m] = result.Result;
                    }
                }

                double totalEarningsByYear = monthlyEarnings.Values.Sum();

                var totalPriceResponse = await _httpClient.GetAsync($"{_apiUrl}/BookingPayment/GetTotalPriceByPaidAndActive?trainerId={trainerId}");
                totalPriceResponse.EnsureSuccessStatusCode();
                var totalPriceJson = await totalPriceResponse.Content.ReadAsStringAsync();
                var totalPriceResult = JsonSerializer.Deserialize<APIResponse<decimal>>(totalPriceJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                ViewBag.TotalRevenue = totalPriceResult?.Code == "1000" ? totalPriceResult.Result : 0m;

                List<DailyEarningResponseDTO> dailyEarnings = new();

                // If a date range is provided, call the API for the range
                if (startDate.HasValue && endDate.HasValue)
                {
                    var rangeResponse = await _httpClient.GetAsync($"{_apiUrl}/BookingPayment/GetRevenueByDateRange?startDate={startDate.Value:yyyy-MM-dd}&endDate={endDate.Value:yyyy-MM-dd}&trainerId={trainerId}");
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
                        ViewBag.Error += " Could not retrieve revenue for the specified date range.";
                    }
                }
                else
                {
                    // If no date range is provided, use the monthly API
                    var dailyEarningsResponse = await _httpClient.GetAsync($"{_apiUrl}/BookingPayment/GetDailyEarnings?year={year}&month={month}&trainerId={trainerId}");
                    dailyEarningsResponse.EnsureSuccessStatusCode();
                    var dailyEarningsJson = await dailyEarningsResponse.Content.ReadAsStringAsync();
                    var dailyEarningsResult = JsonSerializer.Deserialize<APIResponse<List<DailyEarningResponseDTO>>>(dailyEarningsJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (dailyEarningsResult?.Code == "1000")
                    {
                        dailyEarnings = dailyEarningsResult.Result;
                    }
                    else
                    {
                        ViewBag.Error += $" Could not retrieve daily revenue for month {month}/{year}.";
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

                return View("~/Views/DashboardTrainer/Earning.cshtml");
            }
            catch (HttpRequestException ex)
            {
                ViewBag.Error = $"Error calling API: {ex.Message}";
                ViewBag.Year = year == 0 ? DateTime.Now.Year : year;
                ViewBag.Month = month == 0 ? DateTime.Now.Month : month;
                ViewBag.MonthlyEarnings = new Dictionary<int, double>();
                ViewBag.TotalEarningsByYear = 0.0;
                ViewBag.TotalRevenue = 0m;
                ViewBag.DailyEarnings = new List<DailyEarningResponseDTO>();
                ViewBag.CurrentMonthEarnings = 0.0;
                return View("~/Views/DashboardTrainer/Earning.cshtml");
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

            var trainerID = HttpContext.Session.GetString("TrainerID");
            if (string.IsNullOrEmpty(trainerID) || !int.TryParse(trainerID, out int trainerId))
            {
                ViewBag.Message = "Invalid Trainer ID";
                ViewBag.MessageType = "error";
                return View("~/Views/DashboardTrainer/Earning.cshtml");
            }

            if (year == 0) year = DateTime.Now.Year;
            if (month == 0) month = DateTime.Now.Month;

            var dailyEarnings = new List<DailyEarningResponseDTO>();

            // Lấy dữ liệu từ API
            try
            {
                if (startDate.HasValue && endDate.HasValue)
                {
                    var response = await _httpClient.GetAsync($"{_apiUrl}/BookingPayment/GetRevenueByDateRange?startDate={startDate.Value:yyyy-MM-dd}&endDate={endDate.Value:yyyy-MM-dd}&trainerId={trainerId}");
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
                    else
                    {
                        ViewBag.Message = "Could not retrieve revenue for the specified date range.";
                        ViewBag.MessageType = "error";
                    }
                }
                else
                {
                    var response = await _httpClient.GetAsync($"{_apiUrl}/BookingPayment/GetDailyEarnings?year={year}&month={month}&trainerId={trainerId}");
                    response.EnsureSuccessStatusCode();
                    var json = await response.Content.ReadAsStringAsync();
                    var result = JsonSerializer.Deserialize<APIResponse<List<DailyEarningResponseDTO>>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (result?.Code == "1000")
                    {
                        dailyEarnings = result.Result;
                    }
                    else
                    {
                        ViewBag.Message = $"Could not retrieve daily revenue for month {month:00}/{year}.";
                        ViewBag.MessageType = "error";
                    }
                }

                var templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Resources", "Template", "EarningsTemplate.xlsx");
                using var workbook = new XLWorkbook(templatePath);
                var worksheet = workbook.Worksheet("Sheet1");

                // Header chính
                worksheet.Cell("A1").Value = "GYM FOR YOU";
                worksheet.Range("A1:C1").Merge();
                worksheet.Cell("A1").Style.Font.Bold = true;
                worksheet.Cell("A1").Style.Font.FontSize = 16;
                worksheet.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                // Tiêu đề báo cáo
                worksheet.Cell("A2").Value = "EARNING REPORT";
                worksheet.Range("A2:C2").Merge();
                worksheet.Cell("A2").Style.Font.Bold = true;
                worksheet.Cell("A2").Style.Font.FontSize = 14;
                worksheet.Cell("A2").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                // Thời gian thống kê
                string durationText = startDate.HasValue && endDate.HasValue
                    ? $"From {startDate.Value:dd/MM/yyyy} to {endDate.Value:dd/MM/yyyy}"
                    : $"Month {month:00}/{year}";
                worksheet.Cell("A3").Value = durationText;
                worksheet.Range("A3:C3").Merge();
                worksheet.Cell("A3").Style.Font.Italic = true;
                worksheet.Cell("A3").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                // Header bảng
                int startRow = 5;
                worksheet.Cell(startRow, 1).Value = "Date";
                worksheet.Cell(startRow, 2).Value = "Quantity Sold";
                worksheet.Cell(startRow, 3).Value = "Revenue";
                var headerRange = worksheet.Range(startRow, 1, startRow, 3);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                // Ghi dữ liệu
                for (int i = 0; i < dailyEarnings.Count; i++)
                {
                    var row = startRow + 1 + i;
                    worksheet.Cell(row, 1).Value = dailyEarnings[i].Date.ToString("yyyy-MM-dd");
                    worksheet.Cell(row, 2).Value = dailyEarnings[i].TransactionCount;
                    worksheet.Cell(row, 3).Value = dailyEarnings[i].Earning;
                    worksheet.Cell(row, 3).Style.NumberFormat.Format = "#,##0 \"₫\""; // Định dạng VND
                }

                // Tổng kết
                int totalRow = startRow + 1 + dailyEarnings.Count;
                worksheet.Cell(totalRow, 2).Value = "Total Transactions";
                worksheet.Cell(totalRow, 2).Style.Font.Bold = true;
                worksheet.Cell(totalRow, 3).Value = dailyEarnings.Sum(x => x.TransactionCount);
                worksheet.Cell(totalRow, 3).Style.Font.Bold = true;

                // Total Revenue
                double totalRevenue = (double)dailyEarnings.Sum(x => x.Earning);
                worksheet.Cell(totalRow + 1, 2).Value = "Total Revenue";
                worksheet.Cell(totalRow + 1, 2).Style.Font.Bold = true;
                worksheet.Cell(totalRow + 1, 3).Value = totalRevenue;
                worksheet.Cell(totalRow + 1, 3).Style.Font.Bold = true;
                worksheet.Cell(totalRow + 1, 3).Style.NumberFormat.Format = "#,##0 \"₫\"";

                // Total Revenue - 15%
                double revenueAfterFee = totalRevenue * 0.85;
                worksheet.Cell(totalRow + 2, 2).Value = "Total Revenue - 15%";
                worksheet.Cell(totalRow + 2, 2).Style.Font.Italic = true;
                worksheet.Cell(totalRow + 2, 3).Value = revenueAfterFee;
                worksheet.Cell(totalRow + 2, 3).Style.Font.Italic = true;
                worksheet.Cell(totalRow + 2, 3).Style.NumberFormat.Format = "#,##0 \"₫\"";

                // Final Earning
                worksheet.Cell(totalRow + 3, 2).Value = "Final Earning";
                worksheet.Cell(totalRow + 3, 2).Style.Font.Bold = true;
                worksheet.Cell(totalRow + 3, 3).Value = revenueAfterFee;
                worksheet.Cell(totalRow + 3, 3).Style.Font.Bold = true;
                worksheet.Cell(totalRow + 3, 3).Style.NumberFormat.Format = "#,##0 \"₫\"";

                // Ghi chú cuối trang
                int footerRow = totalRow + 5;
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
            catch (HttpRequestException ex)
            {
                ViewBag.Message = $"Error calling API: {ex.Message}";
                ViewBag.MessageType = "error";
                return View("~/Views/DashboardTrainer/Earning.cshtml");
            }
            catch (Exception ex)
            {
                ViewBag.Message = $"System error: {ex.Message}";
                ViewBag.MessageType = "error";
                return View("~/Views/DashboardTrainer/Earning.cshtml");
            }
        }
    }
}