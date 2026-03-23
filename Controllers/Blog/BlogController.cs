using GFY_GymForYou.HttpResponse;
using GFY_GymForYou.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Authentication;
using System.Net.Http.Headers;

namespace GFY_GymForYou.Controllers.Blog
{
	public class BlogController : Controller
	{
		private readonly HttpClient _httpClient;
		private readonly string _apiUrl;

		public BlogController(HttpClient httpClient, IConfiguration configuration)
		{
			_httpClient = httpClient;
			_apiUrl = configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5214/apigateway";
			//_httpClient.Timeout = TimeSpan.FromSeconds(30); // Set timeout for reliability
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

		// ======================= Blog =======================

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
				var accountId = string.IsNullOrEmpty(HttpContext.Session.GetString("AccountID"))
					? 0
					: int.Parse(HttpContext.Session.GetString("AccountID"));
				var role = string.IsNullOrEmpty(HttpContext.Session.GetString("RoleID"))
					? 0
					: int.Parse(HttpContext.Session.GetString("RoleID"));
				var isAuthenticated = accountId > 0;

				ViewBag.AccountId = accountId;
				ViewBag.Role = role;
				ViewBag.IsAuthenticated = isAuthenticated;

				var response = await _httpClient.GetAsync($"{_apiUrl}/Blogs/GetAll");
				if (!response.IsSuccessStatusCode)
				{
					TempData["Message"] = "Failed to load blog list. Status code: " + response.StatusCode;
					TempData["MessageType"] = "error";
					return View("~/Views/Blog/Index.cshtml", new List<BlogDTO>());
				}

				var json = await response.Content.ReadAsStringAsync();
				var apiResponse = JsonSerializer.Deserialize<APIResponse<List<BlogDTO>>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

				if (apiResponse?.Code != "1000" || apiResponse.Result == null)
				{
					TempData["Message"] = apiResponse?.Code switch
					{
						"1001" => "Blog not found.",
						"1003" => "System error from API.",
						_ => "API returned an error. Error code: " + (apiResponse?.Code ?? "Unknown")
					};
					TempData["MessageType"] = "error";
					return View("~/Views/Blog/Index.cshtml", new List<BlogDTO>());
				}

                //them cart count
               
                ViewBag.AccountId = accountId;

                ViewBag.CartCount = 0;
                try
                {
                    var cartRes = await _httpClient.GetAsync($"{_apiUrl}/Cart/GetCartCount/{accountId}");
                    if (cartRes.IsSuccessStatusCode)
                    {
                        var cartJson = await cartRes.Content.ReadAsStringAsync();
                        var cartApi = JsonSerializer.Deserialize<APIResponse<int>>(cartJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (cartApi?.Code == "1000")
                        {
                            ViewBag.CartCount = cartApi.Result;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error while getting cart: " + ex.Message);
                }
				//--------------------------

                return View("~/Views/Blog/Index.cshtml", apiResponse.Result);
			}
			catch (HttpRequestException ex)
			{
				TempData["Message"] = "API connection error: " + ex.Message;
				TempData["MessageType"] = "error";
				return View("~/Views/Blog/Index.cshtml", new List<BlogDTO>());
			}
			catch (Exception ex)
			{
				TempData["Message"] = "System error: " + ex.Message;
				TempData["MessageType"] = "error";
				return View("~/Views/Blog/Index.cshtml", new List<BlogDTO>());
			}
		}

		public async Task<IActionResult> ManageBlogs()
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
				var accountId = string.IsNullOrEmpty(HttpContext.Session.GetString("AccountID"))
					? 0
					: int.Parse(HttpContext.Session.GetString("AccountID"));
				var role = string.IsNullOrEmpty(HttpContext.Session.GetString("RoleID"))
					? 0
					: int.Parse(HttpContext.Session.GetString("RoleID"));
				var isAuthenticated = accountId > 0;

				// In giá trị role ra console để kiểm tra
				Console.WriteLine($"Current Role: {role}, AccountId: {accountId}, IsAuthenticated: {isAuthenticated}");

				if (!isAuthenticated || role != 1) // Chỉ admin (role 1) được truy cập
				{
					TempData["Message"] = "You do not have access to the blog management page!";
					TempData["MessageType"] = "error";
					Console.WriteLine("Redirecting to Index due to role or authentication issue.");
					return RedirectToAction("Index");
				}

				await RefreshTokenIfNeeded();

				var response = await _httpClient.GetAsync($"{_apiUrl}/Blogs/GetAll");
				if (!response.IsSuccessStatusCode)
				{
					TempData["Message"] = "Failed to load blog list. Status code: " + response.StatusCode;
					TempData["MessageType"] = "error";
					return View("~/Views/Blog/ManageBlogs.cshtml", new List<BlogDTO>());
				}

				var json = await response.Content.ReadAsStringAsync();
				var apiResponse = JsonSerializer.Deserialize<APIResponse<List<BlogDTO>>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

				if (apiResponse?.Code != "1000" || apiResponse.Result == null)
				{
					TempData["Message"] = apiResponse?.Code switch
					{
						"1001" => "Blog not found.",
						"1003" => "System error from API.",
						_ => "API returned an error. Error code: " + (apiResponse?.Code ?? "Unknown")
					};
					TempData["MessageType"] = "error";
					return View("~/Views/Blog/ManageBlogs.cshtml", new List<BlogDTO>());
				}

				return View("~/Views/Blog/ManageBlogs.cshtml", apiResponse.Result);
			}
			catch (HttpRequestException ex)
			{
				TempData["Message"] = "API connection error: " + ex.Message;
				TempData["MessageType"] = "error";
				return View("~/Views/Blog/ManageBlogs.cshtml", new List<BlogDTO>());
			}
			catch (Exception ex)
			{
				TempData["Message"] = "System error: " + ex.Message;
				TempData["MessageType"] = "error";
				return View("~/Views/Blog/ManageBlogs.cshtml", new List<BlogDTO>());
			}
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(BlogCRUDDTO blog)
		{
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            var (isAuthenticated, accountId, role) = GetUserInfo();
			if (!isAuthenticated)
			{
				return Json(new { success = false, message = "Please login to create blog!" });
			}

			if (role != 3) // Chỉ Trainer (role 3) được tạo blog
			{
				return Json(new { success = false, message = "You do not have permission to create a blog!" });
			}

			if (!ModelState.IsValid)
			{
				return Json(new { success = false, message = "Invalid data. Please check again." });
			}

			blog.AccountID = accountId; // Gán AccountID của người tạo
			await RefreshTokenIfNeeded();

			try
			{
				var content = new StringContent(JsonSerializer.Serialize(blog), Encoding.UTF8, "application/json");
				var response = await _httpClient.PostAsync($"{_apiUrl}/Blogs/Add", content);

				if (!response.IsSuccessStatusCode)
				{
					var json = await response.Content.ReadAsStringAsync();
					var apiResponse = JsonSerializer.Deserialize<APIResponse<BlogCRUDDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

					var message = apiResponse?.Code switch
					{
						"1001" => "Account does not exist.",
						"1003" => "Error adding blog.",
						_ => "Error adding blog. Status code: " + response.StatusCode
					};
					return Json(new { success = false, message = message });
				}

				return Json(new { success = true, message = "Blog added successfully!" });
			}
			catch (Exception ex)
			{
				return Json(new { success = false, message = "System error: " + ex.Message });
			}
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(BlogCRUDDTO blog)
		{
            ViewBag.Message = "";
            ViewBag.MessageType = "";

            var token = HttpContext.Session.GetString("JWTToken");
            var userJson = HttpContext.Session.GetString("UserInfo");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Authentication");
            }
            var (isAuthenticated, accountId, role) = GetUserInfo();
			if (!isAuthenticated)
			{
				return Json(new { success = false, message = "Please login to edit blog!" });
			}

			if (role != 3)
			{
				return Json(new { success = false, message = "You do not have permission to edit the blog (invalid role)!" });
			}

			// Debug giá trị AccountID để kiểm tra
			Console.WriteLine($"Session AccountID: {accountId}, Blog AccountID: {blog.AccountID}");

			if (blog.AccountID != accountId) // Kiểm tra quyền sở hữu
			{
				return Json(new { success = false, message = "You do not have permission to edit this blog (AccountID does not match)!" });
			}

			if (!ModelState.IsValid)
			{
				return Json(new { success = false, message = "Invalid data. Please check again.." });
			}

			await RefreshTokenIfNeeded();

			try
			{
				var content = new StringContent(JsonSerializer.Serialize(blog), Encoding.UTF8, "application/json");
				var response = await _httpClient.PutAsync($"{_apiUrl}/Blogs/Edit", content);

				if (!response.IsSuccessStatusCode)
				{
					var json = await response.Content.ReadAsStringAsync();
					var apiResponse = JsonSerializer.Deserialize<APIResponse<BlogCRUDDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

					var message = apiResponse?.Code switch
					{
						"1001" => "Blog not found.",
						"1003" => "Error updating blog.",
						_ => "Error updating blog. Status code: " + response.StatusCode
					};
					return Json(new { success = false, message = message });
				}

				return Json(new { success = true, message = "Blog update successful!" });
			}
			catch (Exception ex)
			{
				return Json(new { success = false, message = "System error: " + ex.Message });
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
            var (isAuthenticated, accountId, role) = GetUserInfo();
            if (!isAuthenticated)
            {
                return Json(new { success = false, message = "Please login to delete blog!" });
            }

            await RefreshTokenIfNeeded();

            try
            {
                var getResponse = await _httpClient.GetAsync($"{_apiUrl}/Blogs/GetById/{id}");
                if (!getResponse.IsSuccessStatusCode)
                {
                    return Json(new { success = false, message = $"Blog not found. Status code: {getResponse.StatusCode}" });
                }

                var json = await getResponse.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<BlogDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (apiResponse == null || apiResponse.Result == null)
                {
                    return Json(new { success = false, message = "Unable to deserialize blog data from API." });
                }
                var blog = apiResponse.Result;

                // Kiểm tra quyền xóa
                if (role != 1) // Nếu không phải Admin (role 1)
                {
                    if (role != 3 || blog.AccountID != accountId) // Phải là Trainer (role 3) và là chủ nhân của blog
                    {
                        return Json(new { success = false, message = "You do not have permission to delete this blog!" });
                    }
                }

                // Xóa tất cả comment liên quan đến blog
                var deleteCommentsResponse = await _httpClient.DeleteAsync($"{_apiUrl}/Blogs/DeleteCommentsByBlogId/{id}");
                if (!deleteCommentsResponse.IsSuccessStatusCode)
                {
                    var commentsJson = await deleteCommentsResponse.Content.ReadAsStringAsync();
                    var commentsApiResponse = JsonSerializer.Deserialize<APIResponse<object>>(commentsJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    var message = commentsApiResponse?.Code switch
                    {
                        "1001" => "No comments found.",
                        "1003" => "Error when deleting comment.",
                        _ => $"Error deleting comment. Status code: {deleteCommentsResponse.StatusCode}"
                    };
                    return Json(new { success = false, message = message });
                }

                // Xóa blog
                var response = await _httpClient.DeleteAsync($"{_apiUrl}/Blogs/Delete/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    var deleteJson = await response.Content.ReadAsStringAsync();
                    var deleteApiResponse = string.IsNullOrEmpty(deleteJson)
                        ? null
                        : JsonSerializer.Deserialize<APIResponse<object>>(deleteJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    var message = deleteApiResponse?.Code switch
                    {
                        "1001" => "Blog not found.",
                        "1003" => "Error deleting blog.",
                        _ => $"Error deleting blog. Status code: {response.StatusCode}"
                    };
                    return Json(new { success = false, message = message ?? "Unknown error while deleting blog." });
                }

                return Json(new { success = true, message = "Delete blog and comment successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "System error: " + ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteManage(int id)
        {
            var (isAuthenticated, accountId, role) = GetUserInfo();
            if (!isAuthenticated)
            {
                return Json(new { success = false, message = "Please login to delete blog!" });
            }

            await RefreshTokenIfNeeded();

            try
            {
                var getResponse = await _httpClient.GetAsync($"{_apiUrl}/Blogs/GetById/{id}");
                if (!getResponse.IsSuccessStatusCode)
                {
                    return Json(new { success = false, message = $"Blog not found. Status code: {getResponse.StatusCode}" });
                }

                var json = await getResponse.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<BlogDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (apiResponse == null || apiResponse.Result == null)
                {
                    return Json(new { success = false, message = "Unable to deserialize blog data from API." });
                }
                var blog = apiResponse.Result;

                // Kiểm tra quyền xóa
                if (role != 1) // Nếu không phải Admin (role 1)
                {
                    if (role != 3 || blog.AccountID != accountId) // Phải là Trainer (role 3) và là chủ nhân của blog
                    {
                        return Json(new { success = false, message = "You do not have permission to delete this blog!" });
                    }
                }

                // Xóa tất cả comment liên quan đến blog
                var deleteCommentsResponse = await _httpClient.DeleteAsync($"{_apiUrl}/Blogs/DeleteCommentsByBlogId/{id}");
                if (!deleteCommentsResponse.IsSuccessStatusCode)
                {
                    var commentsJson = await deleteCommentsResponse.Content.ReadAsStringAsync();
                    var commentsApiResponse = JsonSerializer.Deserialize<APIResponse<object>>(commentsJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    var message = commentsApiResponse?.Code switch
                    {
                        "1001" => "No comments found.",
                        "1003" => "Error when deleting comment.",
                        _ => $"Error deleting comment. Status code: {deleteCommentsResponse.StatusCode}"
                    };
                    return Json(new { success = false, message = message });
                }

                // Xóa blog
                var response = await _httpClient.DeleteAsync($"{_apiUrl}/Blogs/Delete/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    var deleteJson = await response.Content.ReadAsStringAsync();
                    var deleteApiResponse = string.IsNullOrEmpty(deleteJson)
                        ? null
                        : JsonSerializer.Deserialize<APIResponse<object>>(deleteJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    var message = deleteApiResponse?.Code switch
                    {
                        "1001" => "Blog not found.",
                        "1003" => "Error deleting blog.",
                        _ => $"Error deleting blog. Status code: {response.StatusCode}"
                    };
                    return Json(new { success = false, message = message ?? "Unknown error while deleting blog." });
                }

                return RedirectToAction("ManageBlogs", "Blog", new { success = true, message = "Delete blog and comment successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "System error: " + ex.Message });
            }
        }

        // ======================= Blog Comment =======================

        [HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> AddComment(BlogCommentCRUDDTO comment)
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
			if (!isAuthenticated)
			{
				return Json(new { success = false, message = "Please login to add a comment!" });
			}

			comment.AccountID = accountId; // Gán AccountID của người đăng nhập
			await RefreshTokenIfNeeded();

			if (!ModelState.IsValid)
			{
				return Json(new { success = false, message = "Invalid comment data. Please check again.." });
			}

			try
			{
				var content = new StringContent(JsonSerializer.Serialize(comment), Encoding.UTF8, "application/json");
				var response = await _httpClient.PostAsync($"{_apiUrl}/Blogs/AddComment", content);

				if (!response.IsSuccessStatusCode)
				{
					var json = await response.Content.ReadAsStringAsync();
					var apiResponse = JsonSerializer.Deserialize<APIResponse<BlogCommentCRUDDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

					var message = apiResponse?.Code switch
					{
						"1001" => "Blog or account does not exist.",
						"1003" => "Error adding comment.",
						_ => "Error adding comment. Status code: " + response.StatusCode
					};
					return Json(new { success = false, message = message });
				}

				return Json(new { success = true, message = "Comment added successfully!" });
			}
			catch (Exception ex)
			{
				return Json(new { success = false, message = "System error: " + ex.Message });
			}
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> EditComment(BlogCommentCRUDDTO comment)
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
			if (!isAuthenticated)
			{
				return Json(new { success = false, message = "Please login to edit comment!" });
			}

			// Debug giá trị AccountID để kiểm tra
			Console.WriteLine($"Session AccountID: {accountId}, Comment AccountID: {comment.AccountID}");

			if (comment.AccountID != accountId) // Chỉ chủ sở hữu được sửa
			{
				return Json(new { success = false, message = "You do not have permission to edit this comment (AccountID does not match)!" });
			}

			await RefreshTokenIfNeeded();

			if (!ModelState.IsValid)
			{
				return Json(new { success = false, message = "Invalid comment data. Please check again.." });
			}

			try
			{
				var content = new StringContent(JsonSerializer.Serialize(comment), Encoding.UTF8, "application/json");
				var response = await _httpClient.PutAsync($"{_apiUrl}/Blogs/UpdateComment", content);

				if (!response.IsSuccessStatusCode)
				{
					var json = await response.Content.ReadAsStringAsync();
					var apiResponse = JsonSerializer.Deserialize<APIResponse<BlogCommentCRUDDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

					var message = apiResponse?.Code switch
					{
						"1001" => "No comments found.",
						"1003" => "Error while editing comment.",
						_ => "Error while editing comment. Status code: " + response.StatusCode
					};
					return Json(new { success = false, message = message });
				}

				return Json(new { success = true, message = "Comment edited successfully!" });
			}
			catch (Exception ex)
			{
				return Json(new { success = false, message = "System error: " + ex.Message });
			}
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteComment(int commentId)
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
			if (!isAuthenticated)
			{
				return Json(new { success = false, message = "Please login to delete comment!" });
			}

			await RefreshTokenIfNeeded();

			try
			{
				var getResponse = await _httpClient.GetAsync($"{_apiUrl}/Blogs/GetCommentById/{commentId}");
				if (!getResponse.IsSuccessStatusCode)
				{
					return Json(new { success = false, message = "No comments found." });
				}

				var json = await getResponse.Content.ReadAsStringAsync();
				var apiResponse = JsonSerializer.Deserialize<APIResponse<BlogCommentCRUDDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
				var comment = apiResponse?.Result;

				// Debug giá trị AccountID để kiểm tra
				Console.WriteLine($"Session AccountID: {accountId}, Comment AccountID: {comment.AccountID}");

				if (comment.AccountID != accountId) // Chỉ chủ sở hữu được xóa
				{
					return Json(new { success = false, message = "You do not have permission to delete this comment.!" });
				}

				var response = await _httpClient.DeleteAsync($"{_apiUrl}/Blogs/DeleteComment/{commentId}");

				if (!response.IsSuccessStatusCode)
				{
					var deleteJson = await response.Content.ReadAsStringAsync();
					var deleteApiResponse = JsonSerializer.Deserialize<APIResponse<object>>(deleteJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

					var message = deleteApiResponse?.Code switch
					{
						"1001" => "No comments found.",
						"1003" => "Error deleting comment.",
						_ => "Error deleting comment. Status code: " + response.StatusCode
					};
					return Json(new { success = false, message = message });
				}

				return Json(new { success = true, message = "Comment deleted successfully!" });
			}
			catch (Exception ex)
			{
				return Json(new { success = false, message = "System error: " + ex.Message });
			}
		}
	}
}