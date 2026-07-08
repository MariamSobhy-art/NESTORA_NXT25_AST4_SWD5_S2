using Microsoft.AspNetCore.Mvc;
using Nestora.Application.DTOs.Subscription;
using Nestora.Web.Models;
using Nestora.Web.Models.Subscription;
using Nestora.Web.Services;

namespace Nestora.Web.Controllers;

public class SubscriptionController : Controller
{
    private readonly IApiService _apiService;

    public SubscriptionController(IApiService apiService)
    {
        _apiService = apiService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var token = Request.Cookies["NestoraToken"];
        
        // Fetch packages (anonymous allowed)
        var packagesResult = await _apiService.GetAsync<ApiResponseModel<List<SubscriptionPackageDto>>>(
            "api/subscription/packages");

        var packages = packagesResult?.IsSuccess == true ? packagesResult.Data : new List<SubscriptionPackageDto>();

        UserSubscriptionDto? currentSub = null;
        if (!string.IsNullOrEmpty(token))
        {
            var subResult = await _apiService.GetAsync<ApiResponseModel<UserSubscriptionDto>>(
                "api/subscription/my", token);
            if (subResult?.IsSuccess == true)
            {
                currentSub = subResult.Data;
            }
        }

        var viewModel = new SubscriptionIndexViewModel
        {
            CurrentSubscription = currentSub,
            Packages = packages ?? new List<SubscriptionPackageDto>()
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Subscribe(int packageId)
    {
        var token = Request.Cookies["NestoraToken"];
        if (string.IsNullOrEmpty(token))
        {
            TempData["ErrorMessage"] = "Please login first to subscribe.";
            return RedirectToAction("Login", "Account");
        }

        var dto = new SubscribeDto { SubscriptionPackageId = packageId };
        var result = await _apiService.PostAsync<ApiResponseModel<UserSubscriptionDto>>(
            "api/subscription/subscribe", dto, token);

        if (result?.IsSuccess == true)
        {
            TempData["SuccessMessage"] = "Successfully subscribed to the package!";
        }
        else
        {
            TempData["ErrorMessage"] = result?.Message ?? "Failed to subscribe to package.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Renew()
    {
        var token = Request.Cookies["NestoraToken"];
        if (string.IsNullOrEmpty(token))
        {
            TempData["ErrorMessage"] = "Please login first to renew.";
            return RedirectToAction("Login", "Account");
        }

        var result = await _apiService.PostAsync<ApiResponseModel<UserSubscriptionDto>>(
            "api/subscription/renew", new { }, token);

        if (result?.IsSuccess == true)
        {
            TempData["SuccessMessage"] = "Successfully renewed your subscription!";
        }
        else
        {
            TempData["ErrorMessage"] = result?.Message ?? "Failed to renew subscription.";
        }

        return RedirectToAction(nameof(Index));
    }
}
