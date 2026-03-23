using GFY_GymForYou.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text;
using GFY_GymForYou.Models.DTO;


namespace GFY_GymForYou.Controllers.Admin
{

    [Route("Admin/[controller]/[action]")]
    public class FoodController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl;

        public FoodController(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _apiUrl = config["ApiSettings:BaseUrl"] ?? "http://localhost:5214/apigateway";
        }

        public async Task<IActionResult> Index(int page = 1, int pageSize = 10)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            var response = await _httpClient.GetAsync($"{_apiUrl}/food/foods");

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Message = "Không thể tải danh sách món ăn.";
                ViewBag.MessageType = "error";
                return View(new List<Models.Food>());
            }

            var json = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<APIResponse<List<Models.Food>>>(
                json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var allFoods = apiResponse?.Result ?? new List<Models.Food>();
            int totalItems = allFoods.Count;

            var pagedData = allFoods
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);
            int startPage = Math.Max(1, page - 2);
            int endPage = Math.Min(totalPages, page + 2);

            ViewBag.CurrentPage = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalItems = totalItems;
            ViewBag.TotalPages = totalPages;
            ViewBag.StartPage = startPage;
            ViewBag.EndPage = endPage;

            return View("~/Views/Admin/Food/Index.cshtml", pagedData);
        }


        // GET: Form thêm mới
        public async Task<IActionResult> Create()
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            await LoadGroupsAsync();
            return View("~/Views/Admin/Food/Create.cshtml");
        }

        // POST: Thêm mới
        [HttpPost]
        public async Task<IActionResult> Create(FoodCreateDTO dto)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            if (!ModelState.IsValid)
            {
                await LoadGroupsAsync();
                return View("~/Views/Admin/Food/Create.cshtml", dto);
            }

            var content = new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_apiUrl}/food/foods", content);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Message = "Thêm món ăn thất bại.";
                ViewBag.MessageType = "error";
                await LoadGroupsAsync();
                return View("~/Views/Admin/Food/Create.cshtml", dto);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Form chỉnh sửa
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            var response = await _httpClient.GetAsync($"{_apiUrl}/food/foods/{id}");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Message = "Không tìm thấy món ăn.";
                ViewBag.MessageType = "error";
                return RedirectToAction(nameof(Index));
            }

            var json = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<APIResponse<Models.Food>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var food = apiResponse?.Result;
            if (food == null)
            {
                return RedirectToAction(nameof(Index));
            }

            var dto = new FoodUpdateDTO
            {
                Id = food.Id,
                Name = food.Name,
                NutritionGroupId = food.NutritionGroupId,
                Calories = food.Calories,
                Protein = food.Protein,
                Carbs = food.Carbs,
                Fat = food.Fat,
                Description = food.Description,
                ImageUrl = food.ImageUrl
            };

            await LoadGroupsAsync();
            return View("~/Views/Admin/Food/Edit.cshtml", dto);
        }

        // POST: Chỉnh sửa
        [HttpPost]
        public async Task<IActionResult> Edit(int id, FoodUpdateDTO dto)
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            if (id != dto.Id)
            {
                ViewBag.Message = "ID không khớp.";
                ViewBag.MessageType = "error";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                await LoadGroupsAsync();
                return View("~/Views/Admin/Food/Edit.cshtml", dto);
            }

            var content = new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"{_apiUrl}/food/foods/{id}", content);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Message = "Cập nhật thất bại.";
                ViewBag.MessageType = "error";
                await LoadGroupsAsync();
                return View("~/Views/Admin/Food/Edit.cshtml", dto);
            }

            return RedirectToAction(nameof(Index));
        }

        // Load nhóm dinh dưỡng cho select option
        private async Task LoadGroupsAsync()
        {
            var response = await _httpClient.GetAsync($"{_apiUrl}/food/groups");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Groups = new List<NutritionGroup>();
                return;
            }

            var json = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<APIResponse<List<NutritionGroup>>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            ViewBag.Groups = apiResponse?.Result ?? new List<NutritionGroup>();
        }

        [HttpPost]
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
            var response = await _httpClient.DeleteAsync($"{_apiUrl}/food/foods/{id}");
            if (!response.IsSuccessStatusCode)
            {
                TempData["Message"] = "Xóa thất bại.";
                TempData["MessageType"] = "error";
            }
            else
            {
                TempData["Message"] = "Xóa thành công.";
                TempData["MessageType"] = "success";
            }

            return RedirectToAction(nameof(Index));
        }

    }
}
