using GFY_GymForYou.HttpResponse;
using GFY_GymForYou.Models.DTOs;
using GFY_GymForYou.UtilityTools;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace GFY_GymForYou.Controllers
{
    public class ChatController : BaseController
    {
        private readonly HttpClient _httpClient;
        private readonly IWebHostEnvironment _environment;
        private readonly string _apiUrl = "http://localhost:5214/apigateway";
        private readonly IHubContext<ChatHub> _hubContext;

        public ChatController(HttpClient httpClient, IWebHostEnvironment environment, IHubContext<ChatHub> hubContext) : base(httpClient)
        {
            _httpClient = httpClient;
            _environment = environment;
            _hubContext = hubContext;
        }

        [HttpGet]
        public async Task<IActionResult> Conversation(int otherId)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                ViewBag.Message = "Chưa đăng nhập";
                ViewBag.MessageType = "error";
                return View(new List<MessageDTO>());
            }

            var user = JsonSerializer.Deserialize<AccountDTO>(userJson);
            var userId = user?.Id ?? 0;
            var userRole = user?.RoleName;

            if (userId == 0 || string.IsNullOrEmpty(userRole))
            {
                ViewBag.Message = "Không xác định được người dùng.";
                ViewBag.MessageType = "error";
                return View(new List<MessageDTO>());
            }

            int customerId, trainerId;
            if (userRole == "Customer")
            {
                customerId = userId;
                trainerId = otherId;
            }
            else if (userRole == "Trainer")
            {
                trainerId = userId;
                customerId = otherId;
            }
            else
            {
                ViewBag.Message = "Bạn không có quyền truy cập.";
                ViewBag.MessageType = "error";
                return View(new List<MessageDTO>());
            }

            try
            {
                var response = await _httpClient.GetAsync($"{_apiUrl}/Message/conversation?customerId={customerId}&trainerId={trainerId}");
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Không thể lấy danh sách tin nhắn.";
                    ViewBag.MessageType = "error";
                    return View(new List<MessageDTO>());
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<List<MessageDTO>>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                ViewBag.CustomerId = customerId;
                ViewBag.TrainerId = trainerId;

                return View(apiResponse?.Result ?? new List<MessageDTO>());
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Lỗi hệ thống: " + ex.Message;
                ViewBag.MessageType = "error";
                return View(new List<MessageDTO>());
            }
        }
        [HttpGet]
        public async Task<IActionResult> Messenger(int? otherId)
        {
            var userJson = HttpContext.Session.GetString("UserInfo");
            if (string.IsNullOrEmpty(userJson))
                return RedirectToAction("Login", "Authentication");

            var user = JsonSerializer.Deserialize<AccountDTO>(userJson);
            var userId = user.Id;

            // Gọi API lấy danh sách conversation ban đầu
            var convoRes = await _httpClient.GetAsync($"{_apiUrl}/Message/conversations?userId={userId}");
            var convoJson = await convoRes.Content.ReadAsStringAsync();
            var conversations = JsonSerializer.Deserialize<APIResponse<List<ConversationDTO>>>(convoJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })?.Result ?? new List<ConversationDTO>();

            List<MessageDTO> messages = new();

            if (otherId.HasValue)
            {
                // Xác định ai là trainer / customer
                int customerId = user.RoleName == "Customer" ? user.Id : otherId.Value;
                int trainerId = user.RoleName == "Trainer" ? user.Id : otherId.Value;

                ViewBag.CustomerId = customerId;
                ViewBag.TrainerId = trainerId;

                // Gọi API lấy toàn bộ tin nhắn giữa hai người
                var msgRes = await _httpClient.GetAsync($"{_apiUrl}/Message/conversation?customerId={customerId}&trainerId={trainerId}");
                if (msgRes.IsSuccessStatusCode)
                {
                    var msgJson = await msgRes.Content.ReadAsStringAsync();
                    messages = JsonSerializer.Deserialize<APIResponse<List<MessageDTO>>>(msgJson,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true })?.Result ?? new List<MessageDTO>();

                    // Gọi mark-as-read nếu có tin nhắn
                    var convoId = messages.FirstOrDefault()?.ConversationId ?? 0;
                    if (convoId > 0)
                    {
                        var markRead = new
                        {
                            ConversationId = convoId,
                            ReceiverId = userId
                        };

                        var markJson = new StringContent(JsonSerializer.Serialize(markRead), Encoding.UTF8, "application/json");
                        await _httpClient.PostAsync($"{_apiUrl}/Message/mark-as-read", markJson);
                    }

                    // Cập nhật lại conversation để hiển thị UnreadCount = 0
                    var updatedConvoRes = await _httpClient.GetAsync($"{_apiUrl}/Message/conversations?userId={userId}");
                    var updatedConvoJson = await updatedConvoRes.Content.ReadAsStringAsync();
                    conversations = JsonSerializer.Deserialize<APIResponse<List<ConversationDTO>>>(updatedConvoJson,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true })?.Result ?? new List<ConversationDTO>();
                }
            }

            // ✅ Lưu otherId vào ViewBag để View xử lý hiển thị opponent chính xác
            ViewBag.OtherId = otherId;

            return View("Messenger", (conversations, messages));
        }

        // Gửi tin nhắn mới
        [HttpPost]
        public async Task<IActionResult> SendMessage([FromForm] MessageCUDTO model)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            var otherId = model.SenderRole == "Customer" ? model.TrainerId : model.CustomerId;

            var jsonContent = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_apiUrl}/Message", jsonContent);
            var responseBody = await response.Content.ReadAsStringAsync(); // <-- Đọc nội dung

            Console.WriteLine("🔁 RESPONSE STATUS: " + response.StatusCode);
            Console.WriteLine("🔁 RESPONSE BODY:");
            Console.WriteLine(responseBody); // <-- In ra nội dung lỗi chi tiết từ API

            if (response.IsSuccessStatusCode)
            {
                // Gửi SignalR sau khi lưu thành công
                var groupName = $"conversation-{model.ConversationId}";
                var time = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

                await _hubContext.Clients.Group(groupName)
                    .SendAsync("ReceiveMessage", model.SenderRole, model.Content, time);

                return RedirectToAction("Conversation", new { otherId });
            }

            TempData["Message"] = "Gửi tin nhắn thất bại.";
            return RedirectToAction("Messenger", new { otherId });
        }


        [HttpGet]
        public async Task<IActionResult> GetUnreadCount()
        {
            var sessionJson = HttpContext.Session.GetString("UserInfo");
            if (string.IsNullOrEmpty(sessionJson)) return Json(new { unreadCount = 0 });

            var user = JsonSerializer.Deserialize<AccountDTO>(sessionJson);
            var response = await _httpClient.GetAsync($"{_apiUrl}/Message/conversations?userId={user.Id}");

            if (!response.IsSuccessStatusCode)
                return Json(new { unreadCount = 0 });

            var json = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<APIResponse<List<ConversationDTO>>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var totalUnread = data?.Result?.Sum(c => c.UnreadCount) ?? 0;

            return Json(new { unreadCount = totalUnread });
        }


        [HttpGet]
        public async Task<IActionResult> ListConversations()
        {
            var userJson = HttpContext.Session.GetString("UserInfo");
            if (string.IsNullOrEmpty(userJson)) return RedirectToAction("Login", "Authentication");

            var user = JsonSerializer.Deserialize<AccountDTO>(userJson);
            var userId = user.Id;

            var response = await _httpClient.GetAsync($"{_apiUrl}/Message/conversations?userId={userId}");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Message = "Không thể lấy danh sách cuộc trò chuyện.";
                return View(new List<ConversationDTO>());
            }

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<APIResponse<List<ConversationDTO>>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            ViewBag.UserId = userId;
            return View(result?.Result ?? new List<ConversationDTO>());
        }



    }
}
