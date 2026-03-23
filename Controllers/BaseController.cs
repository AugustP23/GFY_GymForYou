using GFY_GymForYou.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text.Json;

namespace GFY_GymForYou.Controllers
{
    public class BaseController : Controller
    {
        protected readonly HttpClient _httpClient;
        protected readonly string _apiUrl = "http://localhost:5214/apigateway";

        public BaseController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        protected AccountDTO? GetCurrentUser()
        {
            var userJson = HttpContext.Session.GetString("UserInfo");
            return string.IsNullOrEmpty(userJson)
                ? null
                : JsonSerializer.Deserialize<AccountDTO>(userJson);
        }

        protected int? GetCurrentUserId()
        {
            var idStr = HttpContext.Session.GetString("AccountID");
            return int.TryParse(idStr, out var id) ? id : null;
        }
    }
}
