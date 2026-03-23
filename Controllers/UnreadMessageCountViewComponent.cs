using GFY_GymForYou.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace GFY_GymForYou.Controllers
{
    public class UnreadMessageCountViewComponent : ViewComponent
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl = "http://localhost:5214/apigateway";

        public UnreadMessageCountViewComponent(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var sessionJson = HttpContext.Session.GetString("UserInfo");
            if (string.IsNullOrEmpty(sessionJson))
                return View(0);

            var user = JsonSerializer.Deserialize<AccountDTO>(sessionJson);
            var response = await _httpClient.GetAsync($"{_apiUrl}/Message/conversations?userId={user.Id}");

            if (!response.IsSuccessStatusCode)
                return View(0);

            var json = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<APIResponse<List<ConversationDTO>>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var totalUnread = data?.Result?.Sum(c => c.UnreadCount) ?? 0;

            return View(totalUnread);
        }
    }
}
