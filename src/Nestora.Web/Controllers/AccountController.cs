using Microsoft.AspNetCore.Mvc;
using Nestora.Web.Models;
using Nestora.Web.Models.Auth;
using Nestora.Web.Services;

namespace Nestora.Web.Controllers;

public class AccountController : Controller
{
    private readonly IApiService _apiService;
    private readonly IConfiguration _configuration;

    public AccountController(IApiService apiService, IConfiguration configuration)
    {
        _apiService = apiService;
        _configuration = configuration;
    }

    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _apiService.PostAsync<ApiResponseModel<AuthResponseModel>>(
            "api/auth/register", new
            {
                model.FirstName,
                model.LastName,
                model.Email,
                model.Password,
                model.ConfirmPassword,
                model.PhoneNumber,
                model.Role
            });

        if (result == null || !result.IsSuccess)
        {
            if (result?.Errors?.Any() == true)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error);
            }
            else
            {
                ModelState.AddModelError(string.Empty, result?.Message ?? "Registration failed.");
            }
            return View(model);
        }

        SetAuthCookies(result.Data!);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _apiService.PostAsync<ApiResponseModel<AuthResponseModel>>(
            "api/auth/login", new
            {
                model.Email,
                model.Password
            });

        if (result == null || !result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result?.Message ?? "Invalid email or password.");
            return View(model);
        }

        SetAuthCookies(result.Data!);

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        var token = Request.Cookies["NestoraToken"];
        if (!string.IsNullOrEmpty(token))
        {
            await _apiService.PostAsync<ApiResponseModel<string>>("api/auth/logout", new { }, token);
        }

        Response.Cookies.Delete("NestoraToken");
        Response.Cookies.Delete("NestoraRefreshToken");
        Response.Cookies.Delete("NestoraUserName");
        Response.Cookies.Delete("NestoraUserRole");

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult ForgotPassword()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _apiService.PostAsync<ApiResponseModel<string>>(
            "api/auth/forgot-password", new { model.Email });

        if (result != null && result.IsSuccess)
        {
            ViewBag.ResetToken = result.Data;
            ViewBag.Email = model.Email;
            return View("ForgotPasswordConfirmation");
        }

        ModelState.AddModelError(string.Empty, result?.Message ?? "An error occurred.");
        return View(model);
    }

    [HttpGet]
    public IActionResult ForgotPasswordConfirmation()
    {
        return View();
    }

    [HttpGet]
    public IActionResult ResetPassword(string? email, string? token)
    {
        var model = new ResetPasswordViewModel
        {
            Email = email ?? string.Empty,
            Token = token ?? string.Empty
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _apiService.PostAsync<ApiResponseModel<string>>(
            "api/auth/reset-password", new
            {
                model.Email,
                model.Token,
                model.NewPassword,
                model.ConfirmPassword
            });

        if (result != null && result.IsSuccess)
        {
            TempData["SuccessMessage"] = "Password has been reset successfully. Please login.";
            return RedirectToAction("Login");
        }

        if (result?.Errors?.Any() == true)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error);
        }
        else
        {
            ModelState.AddModelError(string.Empty, result?.Message ?? "Password reset failed.");
        }

        return View(model);
    }

    public IActionResult AccessDenied()
    {
        return View();
    }

    private void SetAuthCookies(AuthResponseModel auth)
    {
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = auth.TokenExpiration
        };

        Response.Cookies.Append("NestoraToken", auth.Token, cookieOptions);
        Response.Cookies.Append("NestoraRefreshToken", auth.RefreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddDays(7)
        });
        Response.Cookies.Append("NestoraUserName", $"{auth.FirstName} {auth.LastName}",
            new CookieOptions { Expires = auth.TokenExpiration });
        
        var role = auth.Roles?.FirstOrDefault() ?? "Client";
        Response.Cookies.Append("NestoraUserRole", role,
            new CookieOptions { Expires = auth.TokenExpiration });
    }
}

public class AuthResponseModel
{
    public string UserId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = new();
    public string Token { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime TokenExpiration { get; set; }
}
