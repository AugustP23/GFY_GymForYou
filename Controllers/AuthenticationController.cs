using GFY_GymForYou.HttpResponse;
using GFY_GymForYou.Models;
using GFY_GymForYou.Models.DTOs;
using GFY_GymForYou.UtilityTools;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Mvc;
using MimeKit;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mail;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace GFY_GymForYou.Controllers
{
    public class AuthenticationController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly IWebHostEnvironment _environment;
        private readonly string _apiUrl = "http://localhost:5214/apigateway";

        public AuthenticationController(HttpClient httpClient, IWebHostEnvironment environment)
        {
            _httpClient = httpClient;
            _environment = environment;
        }

        public IActionResult Login()
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";
            var token = HttpContext.Session.GetString("JWTToken");
            if (token != null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View(new LoginModel());
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromForm] LoginModel model, [FromForm] bool RememberMe)
        {
            try
            {
                var jsonContent = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{_apiUrl}/Authentication/Login", jsonContent);
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Query error";
                    ViewBag.MessageType = "error";
                    return View(model);
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<ApplicationUser>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                string codeResult = apiResponse.Code;
                var item = apiResponse.Result;

                if (codeResult == "1002")
                {
                    ViewBag.Message = "Invalid email or password.";
                    ViewBag.MessageType = "error";
                    return View(model);
                }
                else if (codeResult == "1001")
                {
                    ViewBag.Message = "System error occurred.";
                    ViewBag.MessageType = "error";
                    return View(model);
                }
                else if (codeResult == "1003")
                {
                    ViewBag.Message = "Your account has been locked.";
                    ViewBag.MessageType = "error";
                    return View(model);
                }
                else if (codeResult == "1000")
                {
                    ViewBag.Message = "Login Successful";
                    ViewBag.MessageType = "success";
                    HttpContext.Session.SetString("JWTToken", item.Token);
                    HttpContext.Session.SetString("RefreshToken", item.RefreshToken);
                    HttpContext.Session.SetString("TokenExpiry", item.RefreshTokenExpiryTime.ToString());

                    _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", item.Token);

                    if (item.Roles != null && item.Roles.Any())
                    {
                        var mainRole = item.Roles.First();
                        HttpContext.Session.SetString("RoleID", mainRole.ToString());
                        HttpContext.Session.SetString("RoleName", mainRole.Name);
                        var claims = new List<Claim>
                        {
                            new Claim(ClaimTypes.Name, model.Mail),
                            new Claim(ClaimTypes.Role, mainRole.Name)
                        };
                        //claims.AddRange(item.Roles.Select(role => new Claim(ClaimTypes.Role, role.Name)));
                        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                        var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);
                        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal);

                    }
                    else
                    {
                        Console.WriteLine("No roles found for user.");
                    }
                    
                    var responseGetUser = await _httpClient.GetAsync($"{_apiUrl}/Account/GetAccountByMail/{model.Mail}");
                    json = await responseGetUser.Content.ReadAsStringAsync();
                    var apiResponseGetUser = JsonSerializer.Deserialize<APIResponse<AccountDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    var itemUser = apiResponseGetUser.Result;

                    HttpContext.Session.SetString("UserInfo", JsonSerializer.Serialize(itemUser));
                    HttpContext.Session.SetString("AccountID", itemUser.Id.ToString());

                    // Lấy TrainerID
                    var responseGetTrainer = await _httpClient.GetAsync($"{_apiUrl}/Trainers/byAccount/{itemUser.Id}");
                    if (responseGetTrainer.IsSuccessStatusCode)
                    {
                        var trainerJson = await responseGetTrainer.Content.ReadAsStringAsync();
                        var trainerResponse = JsonSerializer.Deserialize<APIResponse<TrainerDTO>>(trainerJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (trainerResponse?.Code == "1000" && trainerResponse.Result != null)
                        {
                            HttpContext.Session.SetString("TrainerID", trainerResponse.Result.ID.ToString());
                            Console.WriteLine($"Session TrainerID = {trainerResponse.Result.ID}");
                        }
                        else
                        {
                            Console.WriteLine("No trainer found for this account.");
                            HttpContext.Session.SetString("TrainerID", "0");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Failed to fetch trainer info.");
                        HttpContext.Session.SetString("TrainerID", "0");
                    }


					if (item.Roles != null && item.Roles.Any())
					{
						var roleId = item.Roles.First().ID;
						HttpContext.Session.SetString("RoleID", roleId.ToString());
						Console.WriteLine($"Session RoleID = {roleId}");
					}
					else
					{
						Console.WriteLine("No roles found for user.");
					}

					if (RememberMe)
                    {
                        CookieOptions options = new CookieOptions
                        {
                            Expires = DateTime.Now.AddDays(7),
                            HttpOnly = true,
                            Secure = false,
                            IsEssential = true
                        };
                        Response.Cookies.Append("RememberMail", model.Mail, options);
                        Response.Cookies.Append("RememberPass", model.Password, options);
                    }
                    else
                    {
                        Response.Cookies.Delete("RememberMail");
                        Response.Cookies.Delete("RememberPass");
                    }

                    string accountIdStr = HttpContext.Session.GetString("AccountID");
                    Console.WriteLine($"Session AccountID = {accountIdStr}");
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ViewBag.Message = "Query error";
                    ViewBag.MessageType = "error";
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Message = "System Error: " + ex.Message;
                ViewBag.MessageType = "error";
                return View(model);
            }
        }

        public IActionResult LoginWithGoogle()
        {
            var properties = new AuthenticationProperties
            {
                RedirectUri = Url.Action("GoogleCallback", "Authentication")
            };
            return Challenge(properties, "Google");
        }


        public async Task<IActionResult> GoogleCallback()
        {
            var result = await HttpContext.AuthenticateAsync("Google");
            var claims = result.Principal?.Identities?.FirstOrDefault()?.Claims;

            var email = claims?.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            var name = claims?.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value;
            var birthDay = claims?.FirstOrDefault(c => c.Type == ClaimTypes.DateOfBirth)?.Value;
            var gender = claims?.FirstOrDefault(c => c.Type == ClaimTypes.Gender)?.Value ?? "Other";

            if (string.IsNullOrEmpty(email))
            {
                TempData["Message"] = "Cannot retrieve Google account information.";
                TempData["MessageType"] = "error";
                return RedirectToAction("Login");
            }

            // Check user exists
            var responseGetUser = await _httpClient.GetAsync($"{_apiUrl}/Account/GetAccountByMail/{email}");
            AccountDTO? user = null;

            if (responseGetUser.IsSuccessStatusCode)
            {
                var userJson = await responseGetUser.Content.ReadAsStringAsync();
                user = JsonSerializer.Deserialize<APIResponse<AccountDTO>>(userJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                })?.Result;
            }

            if (user == null)
            {
                // Register new user
                var registerDto = new GoogleRegister
                {
                    Fullname = name ?? "Google User",
                    Mail = email,
                    Password = Guid.NewGuid().ToString("N")[..10],
                    Birthday = string.IsNullOrEmpty(birthDay) ? null : DateTime.Parse(birthDay),
                    Gender = gender
                };

                var registerContent = new StringContent(JsonSerializer.Serialize(registerDto), Encoding.UTF8, "application/json");
                var registerResult = await _httpClient.PostAsync($"{_apiUrl}/Authentication/Register", registerContent);

                if (!registerResult.IsSuccessStatusCode)
                {
                    TempData["Message"] = "Failed to register from Google account.";
                    TempData["MessageType"] = "error";
                    return RedirectToAction("Login");
                }

                // Fetch new user info after register
                var userResponse = await _httpClient.GetAsync($"{_apiUrl}/Account/GetAccountByMail/{email}");
                var userJson = await userResponse.Content.ReadAsStringAsync();
                user = JsonSerializer.Deserialize<APIResponse<AccountDTO>>(userJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })?.Result;

                if (user == null)
                {
                    TempData["Message"] = "Cannot fetch user info after registration.";
                    return RedirectToAction("Login");
                }

                TempData["UserId"] = user.Id;
                return RedirectToAction("SetPassword"); // Chuyển tới trang đổi mật khẩu lần đầu
            }

            // Login with Google
            var loginModel = new LoginWithGoogle { Mail = email };
            var modelWithHash = new StringContent(JsonSerializer.Serialize(loginModel), Encoding.UTF8, "application/json");
            var responseToken = await _httpClient.PostAsync($"{_apiUrl}/Authentication/LoginWithGoogle", modelWithHash);

            var tokenJson = await responseToken.Content.ReadAsStringAsync();
            var apiTokenResponse = JsonSerializer.Deserialize<APIResponse<ApplicationUser>>(tokenJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            var item = apiTokenResponse?.Result;

            if (apiTokenResponse?.Code != "1000" || item == null)
            {
                TempData["Message"] = "Failed to authenticate using Google.";
                TempData["MessageType"] = "error";
                return RedirectToAction("Login");
            }

            // ✅ Save session
            HttpContext.Session.SetString("JWTToken", item.Token);
            HttpContext.Session.SetString("RefreshToken", item.RefreshToken);
            HttpContext.Session.SetString("TokenExpiry", item.RefreshTokenExpiryTime.ToString());
            HttpContext.Session.SetString("UserInfo", JsonSerializer.Serialize(user));
            HttpContext.Session.SetString("AccountID", user.Id.ToString());
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", item.Token);

            // ✅ Create ClaimsPrincipal with roles
            var claimsList = new List<Claim>
    {
        new Claim(ClaimTypes.Name, user.Fullname),
        new Claim(ClaimTypes.Email, user.Mail),
        new Claim("UserId", user.Id.ToString())
    };

            if (item.Roles != null)
            {
                foreach (var role in item.Roles)
                {
                    claimsList.Add(new Claim(ClaimTypes.Role, role.Name));
                    HttpContext.Session.SetString("RoleID", role.ID.ToString());
                    HttpContext.Session.SetString("RoleName", role.Name);
                }
            }

            var claimsIdentity = new ClaimsIdentity(claimsList, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

            return RedirectToAction("Index", "Home");
        }



        [HttpGet]
        public IActionResult SetPassword()
        {
            if (TempData["UserId"] == null)
            {
                ViewBag.Message = "Unknown user.";
                return RedirectToAction("Login");
            }

            TempData.Keep("UserId");
            return View(new SetPasswordDTO());
        }

  

        [HttpPost]
        public async Task<IActionResult> SetPassword(SetPasswordDTO dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            if (dto.Password != dto.ConfirmPassword)
            {
                ViewBag.Message = "Password does not match.";
                return View(dto);
            }

            if (TempData["UserId"] == null || !int.TryParse(TempData["UserId"].ToString(), out int userId))
            {
                ViewBag.Message = "Unknown account.";
                return RedirectToAction("Login");
            }

            var content = new MultipartFormDataContent
            {
                { new StringContent(userId.ToString()), "id" },
                { new StringContent(dto.Password), "password" }
            };

            var response = await _httpClient.PutAsync($"{_apiUrl}/Account/EditPassword", content);
            var json = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<APIResponse<object>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            Console.WriteLine(json.ToString());

            if (!response.IsSuccessStatusCode || apiResponse == null || apiResponse.Code != "1000")
            {
                ViewBag.Message = "Error when update password.";
                return View(dto);
            }

            TempData.Remove("UserId"); // ✅ Xoá sau khi dùng xong

            ViewBag.Message = "Update password successful!";
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Register()
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";
            var token = HttpContext.Session.GetString("JWTToken");

            if (token != null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Register([FromForm] AccountRegister createDto)
        {
            try
            {

                var multipartContent = new MultipartFormDataContent
                {
                    { new StringContent(createDto.Fullname), "Fullname" },
                    { new StringContent(createDto.Mail), "Mail" },
                    { new StringContent(createDto.Phone ?? ""), "Phone" },
                    { new StringContent(createDto.Password), "Password" },
                    { new StringContent(createDto.RoleId.ToString()), "RoleId" },
                    { new StringContent(createDto.Birthday?.ToString("yyyy-MM-dd") ?? ""), "Birthday" },
                    { new StringContent(createDto.Gender ?? ""), "Gender" },
                    { new StringContent(createDto.Cccd ?? ""), "Cccd" },
                    { new StringContent(createDto.Address ?? ""), "Address" },
                    { new StringContent(createDto.Status ?? "Active"), "Status" }
                };

                if (createDto.Password != createDto.ConfirmPassword)
                {
                    ViewBag.Message = "Confirm password does not match";
                    ViewBag.MessageType = "error";
                    return View();
                }

                createDto.Password = HashTool.Md5Hash(createDto.Password);

                var json = JsonSerializer.Serialize(createDto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_apiUrl}/Authentication/Register", content);

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Query error";
                    ViewBag.MessageType = "error";
                    return View();
                }

                // 🔧 Sửa ở đây: đọc content từ response, không phải từ biến json cũ
                var responseContent = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<APIResponse<ApplicationUser>>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                var codeResult = apiResponse?.Code;


                //Handle send OTP to mail Register
                async Task<IActionResult> HandleSendOtpAndRedirect(string email)
                {
                    // Gửi OTP
                    var otpResponse = await _httpClient.PostAsync(
                        $"{_apiUrl}/Otp/request",
                        new StringContent($"\"{email}\"", Encoding.UTF8, "application/json")
                    );

                    if (!otpResponse.IsSuccessStatusCode)
                        return ReturnError("Successful registration but cannot send OTP code.");

                    // Lấy user để lấy ID
                    var responseGetUser = await _httpClient.GetAsync($"{_apiUrl}/Account/GetAccountByMail/{email}");
                    if (!responseGetUser.IsSuccessStatusCode)
                        return ReturnError("Do not get the newly created account information.");

                    var json = await responseGetUser.Content.ReadAsStringAsync();
                    var getUserResponse = JsonSerializer.Deserialize<APIResponse<AccountDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    var user = getUserResponse?.Result;

                    if (user == null)
                        return ReturnError("Do not get user information.");

                    // Lưu session 5 phút
                    HttpContext.Session.SetWithExpiry("PendingUserId", user.Id.ToString(), TimeSpan.FromMinutes(5));

                    TempData["ShowResend"] = "true";

                    return RedirectToAction("VerifyEmail", new { email });
                }

                return codeResult switch
                {
                    "1000" => await HandleSendOtpAndRedirect(createDto.Mail),
                    "1002" => ReturnError("Email has existed"),
                    _ => ReturnError("Exception when process register")
                };

            }
            catch
            {
                return ReturnError("System error!");
            }

            IActionResult ReturnError(string msg)
            {
                ViewBag.Message = msg;
                ViewBag.MessageType = "error";
                return View();
            }
        }

        [HttpGet]
        public async Task<IActionResult> VerifyEmail(string email)
        {
            ViewBag.Email = email;

            // Kiểm tra session PendingUserId có còn sống không
            var userId = HttpContext.Session.GetIfNotExpired("PendingUserId");
            //if (string.IsNullOrEmpty(userId))
            //{
            //    // Hết thời gian xác minh OTP → xóa tài khoản
            //    var response = await _httpClient.GetAsync($"{_apiUrl}/Account/GetAccountByMail/{email}");
            //    if (response.IsSuccessStatusCode)
            //    {
            //        var content = await response.Content.ReadAsStringAsync();
            //        var userResp = JsonSerializer.Deserialize<APIResponse<AccountDTO>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            //        var user = userResp?.Result;

            //        if (user != null)
            //        {
            //            await _httpClient.DeleteAsync($"{_apiUrl}/Account/Delete/{user.Id}");
            //        }
            //    }

            //    TempData["Message"] = "Đã quá thời gian xác minh OTP. Tài khoản đã bị xóa.";
            //    return RedirectToAction("Register");
            //}

            if (string.IsNullOrEmpty(userId))
            {
                TempData["Message"] = "OTP code has expired.";
                TempData["ShowResend"] = "true";
                return View();
            }

            return View();
        }


        [HttpPost]
        public async Task<IActionResult> VerifyEmail(OtpRequest request)
        {
            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{_apiUrl}/Otp/verify", content);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Email = request.Email;
                ViewBag.Message = "The OTP code do not correct or expired.";
                return View();
            }

            var responseRegister = await _httpClient.GetAsync($"{_apiUrl}/Account/GetAccountByMail/{request.Email}");
            if (responseRegister.IsSuccessStatusCode)
            {
                var contentRegister = await responseRegister.Content.ReadAsStringAsync();
                var userResp = JsonSerializer.Deserialize<APIResponse<AccountCUDTO>>(contentRegister, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                var user = userResp?.Result;

                user.Status = "Active";

                var jsonContent = new StringContent(JsonSerializer.Serialize(user), Encoding.UTF8, "application/json");
                var responseUpdate = await _httpClient.PutAsync($"{_apiUrl}/Account/EditPersonalRegister", jsonContent);
                var jsonRegister = await responseRegister.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<APIResponse<AccountCUDTO>>(jsonRegister, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });


                if (result?.Code == "1000")
                {
                    ViewBag.Message = "Update successful!";
                    ViewBag.MessageType = "success";
                }
                else
                {
                    ViewBag.Message = $"Update failed (Code: {result?.Code})";
                    ViewBag.MessageType = "error";
                }

            }

            return RedirectToAction("Login");
        }

        [HttpPost]
        public async Task<IActionResult> ResendOTP(string email)
        {
            var otpResponse = await _httpClient.PostAsync(
                $"{_apiUrl}/Otp/request",
                new StringContent($"\"{email}\"", Encoding.UTF8, "application/json")
                );

            var responseContent = await otpResponse.Content.ReadAsStringAsync();

            if (!otpResponse.IsSuccessStatusCode)
            {
                TempData["Message"] = JsonDocument.Parse(responseContent)
                    .RootElement.GetProperty("message").GetString() ?? "Can not resend OTP, Please try again!";
                TempData["ShowResend"] = "true";
            }
            else
            {
                TempData["Message"] = "The new OTP code has been sent.";
            }
            return RedirectToAction("VerifyEmail", new { email });
        }

        public IActionResult Logout()
        {
            ViewBag.Message = "";
            ViewBag.MessageType = "";
            HttpContext.Response.Clear();
            HttpContext.Session.Clear();
            _httpClient.DefaultRequestHeaders.Clear();
            ViewBag.Message = "The login session expires!";
            ViewBag.MessageType = "error";
            return RedirectToAction("Login", "Authentication");
        }

        private string GeneratePassword(int minLength, int maxLength)
        {
            string password = string.Empty;

            var chars = "Z!X@C#V$B%N^M&L*K(J)H.G/FDSAQWERTYUIOPzxcvbnmlkjhgfdsaqwertyuiop0123456789";
            var random = new Random();
            try
            {
                int length = random.Next(minLength, maxLength);
                var passwordChars = new char[length];

                for (int i = 0; i < length; i++)
                {
                    passwordChars[i] = chars[random.Next(chars.Length)];
                }

                password = new string(passwordChars);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return password;
        }

        private MimeMessage GenerateMessage(string username, string email, string password)
        {
            MimeMessage message = null;
            try
            {
                message = new MimeMessage();

                MailboxAddress from = new MailboxAddress("GymForYou GFY", "gymforyou.company@gmail.com");

                message.From.Add(from);

                MailboxAddress to = new MailboxAddress(username, email);
                message.To.Add(to);

                message.Subject = "Reset your Password - Gym For You";

                BodyBuilder bodyBuilder = new BodyBuilder();
                bodyBuilder.HtmlBody = $"<h2>Reset your Password</h2>" +
                    $"<p>Dear {username},</p>" +
                    $"<p>We had recently received a request from our website to reset your password. " +
                    $"<strong>If you don't actually do this, please ignore this email and check your account at our website!</strong></p>" +
                    $"<h3>Your new Login Information</h3>" +
                    $"<p>Email: {email}</p>" +
                    $"<p>New Password: <strong><em>{password}</em></strong></p>" +
                    $"<p>Thank you for using our services!</p>" +
                    $"<p></p>" +
                    $"<p><em>This is automatic email, please do not reply to this email!!!</em></p>";

                message.Body = bodyBuilder.ToMessageBody();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return message;
        }

        public IActionResult ForgetPassword()
        {
            //ViewBag.Message = "";
            //ViewBag.MessageType = "";
            //var token = HttpContext.Session.GetString("JWTToken");

            //if (token != null)
            //{
            //    return RedirectToAction("Index", "Home");
            //}
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgetPassword([FromForm] string email)
        {
            try
            {
                var responseGetUser = await _httpClient.GetAsync($"{_apiUrl}/Account/GetAccountByMail/{email}");
                var json = await responseGetUser.Content.ReadAsStringAsync();

                var apiResponse = JsonSerializer.Deserialize<APIResponse<AccountDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (apiResponse?.Result == null)
                {
                    ViewBag.Message = "Email does not existed in the system.";
                    ViewBag.MessageType = "error";
                    return View();
                }

                var user = apiResponse.Result;

                // Tạo mật khẩu mới
                string newPassword = GeneratePassword(8, 8);
                string hashedPassword = HashTool.Md5Hash(newPassword);

                // Gửi email
                var message = GenerateMessage(user.Fullname ?? "User", email, newPassword);
                using (var client = new MailKit.Net.Smtp.SmtpClient())
                {
                    client.Connect("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
                    client.Authenticate("gymforyou.company@gmail.com", "fwcr wpsk ustx bwhl"); // App password!
                    client.Send(message);
                    client.Disconnect(true);
                }

                // Gửi cập nhật mật khẩu
                var content = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("id", user.Id.ToString()),
                    new KeyValuePair<string, string>("password", hashedPassword)
                });

                var updateResponse = await _httpClient.PutAsync($"{_apiUrl}/Account/EditPassword", content);
                var updateJson = await updateResponse.Content.ReadAsStringAsync();
                var updateResult = JsonSerializer.Deserialize<APIResponse<Object>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                Console.WriteLine($"[Debug] UpdateResult.Code = '{updateResult?.Code}'");

                if (updateResult?.Code != "1000")
                {
                    ViewBag.Message = "System error when update password.";
                    ViewBag.MessageType = "error";
                    return View();
                }

                TempData["UserMail"] = user.Mail;

                ViewBag.Message = $"New password is send to email <strong>{email}</strong>.";
                ViewBag.MessageType = "success";
                return View("NewPassword");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                ViewBag.Message = "System error.";
                ViewBag.MessageType = "error";
            }

            return View();
        }

        [HttpGet]
        public IActionResult NewPassword()
        {
            if (TempData["UserMail"] == null)
            {
                ViewBag.Message = "Account cannot be determined.";
                return RedirectToAction("Login");
            }
            TempData.Keep("UserMail");
            return View(new UpdatePasswordAfterForgot());
        }

        [HttpPost]
        public async Task<IActionResult> NewPassword(UpdatePasswordAfterForgot dto)
        {
            try
            {

                string userMail = TempData["UserMail"]?.ToString();

                if (string.IsNullOrEmpty(userMail))
                {
                    ViewBag.Message = "Account cannot be determined.";
                    return RedirectToAction("Login");
                }

                var responseUser = await _httpClient.GetAsync($"{_apiUrl}/Account/GetAccountByMail/{userMail}");
                var json = await responseUser.Content.ReadAsStringAsync();

                var apiResponse = JsonSerializer.Deserialize<APIResponse<AccountDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if(apiResponse?.Result == null)
                {
                    ViewBag.Message = "Email does not exist in the system!";
                    ViewBag.MessageType = "error";
                    return View(); 
                }

                var user = apiResponse.Result;


                if(dto.NewPassword != dto.ConfirmPassword)
                {
                    ViewBag.Message = "Confirm password do not match!";
                    ViewBag.MessageType = "error";
                    return View(dto);
                }

                var content = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("email" , userMail),
                    new KeyValuePair<string, string>("password", HashTool.Md5Hash(dto.Password)),
                    new KeyValuePair<string, string>("newPassword", dto.NewPassword)
                });

                var updateResponse = await _httpClient.PutAsync($"{_apiUrl}/Account/EditPasswordAfterForgot", content);
                var updateJson = await updateResponse.Content.ReadAsStringAsync();
                var updateResult = JsonSerializer.Deserialize<APIResponse<object>>(updateJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                Console.WriteLine($"[Debug] UpdateResult.Code = '{updateResult?.Code}'");
                if (updateResult?.Code != "1000")
                {
                    ViewBag.Message = "System error when update password!";
                    ViewBag.MessageType = "error";
                    return View();
                }
                TempData.Remove("UserMail");
                return RedirectToAction("Login", "Authentication");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                ViewBag.Message = "System error.";
                ViewBag.MessageType = "error";
            }
            return View();
        }

  
    }
}
