using Microsoft.AspNetCore.Mvc;
using Nestora.Web.Models;
using Nestora.Web.Models.Profile;
using Nestora.Web.Services;

namespace Nestora.Web.Controllers;

public class ProfileController : Controller
{
    private readonly IApiService _apiService;

    public ProfileController(IApiService apiService)
    {
        _apiService = apiService;
    }

    [HttpGet]
    public async Task<IActionResult> MyProfile()
    {
        var token = Request.Cookies["NestoraToken"];
        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Account");

        var result = await _apiService.GetAsync<ApiResponseModel<UserProfileViewModel>>(
            "api/user/profile", token);

        if (result == null || !result.IsSuccess)
        {
            TempData["ErrorMessage"] = result?.Message ?? "Failed to load profile.";
            return RedirectToAction("Index", "Home");
        }

        return View(result.Data);
    }

    [HttpGet]
    public async Task<IActionResult> EditProfile()
    {
        var token = Request.Cookies["NestoraToken"];
        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Account");

        var result = await _apiService.GetAsync<ApiResponseModel<UserProfileViewModel>>(
            "api/user/profile", token);

        if (result == null || !result.IsSuccess)
        {
            TempData["ErrorMessage"] = "Failed to load profile.";
            return RedirectToAction("MyProfile");
        }

        var profile = result.Data!;
        var editModel = new EditProfileViewModel
        {
            FirstName = profile.FirstName,
            LastName = profile.LastName,
            PhoneNumber = profile.PhoneNumber,
            Gender = profile.Gender,
            DateOfBirth = profile.DateOfBirth,
            Address = profile.Address
        };

        return View(editModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProfile(EditProfileViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var token = Request.Cookies["NestoraToken"];
        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Account");

        var result = await _apiService.PutAsync<ApiResponseModel<UserProfileViewModel>>(
            "api/user/profile", new
            {
                model.FirstName,
                model.LastName,
                model.PhoneNumber,
                model.Gender,
                model.DateOfBirth,
                model.Address
            }, token);

        if (result != null && result.IsSuccess)
        {
            TempData["SuccessMessage"] = "Profile updated successfully.";
            return RedirectToAction("MyProfile");
        }

        if (result?.Errors?.Any() == true)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error);
        }
        else
        {
            ModelState.AddModelError(string.Empty, result?.Message ?? "Profile update failed.");
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadProfileImage(IFormFile profileImage)
    {
        var token = Request.Cookies["NestoraToken"];
        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Account");

        if (profileImage == null || profileImage.Length == 0)
        {
            TempData["ErrorMessage"] = "Please select an image.";
            return RedirectToAction("MyProfile");
        }

        var content = new MultipartFormDataContent();
        var streamContent = new StreamContent(profileImage.OpenReadStream());
        streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(profileImage.ContentType);
        content.Add(streamContent, "file", profileImage.FileName);

        var result = await _apiService.PostFormAsync<ApiResponseModel<string>>(
            "api/user/profile/upload-image", content, token);

        if (result != null && result.IsSuccess)
        {
            TempData["SuccessMessage"] = "Profile image uploaded successfully.";
        }
        else
        {
            TempData["ErrorMessage"] = result?.Message ?? "Image upload failed.";
        }

        return RedirectToAction("MyProfile");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SubmitVerification(string nationalIdNumber, IFormFile nationalIdImage)
    {
        var token = Request.Cookies["NestoraToken"];
        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Account");

        if (nationalIdImage == null || nationalIdImage.Length == 0)
        {
            TempData["ErrorMessage"] = "Please upload your National ID image.";
            return RedirectToAction("MyProfile");
        }

        var content = new MultipartFormDataContent();
        content.Add(new StringContent(nationalIdNumber), "NationalIdNumber");
        var streamContent = new StreamContent(nationalIdImage.OpenReadStream());
        streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(nationalIdImage.ContentType);
        content.Add(streamContent, "nationalIdImage", nationalIdImage.FileName);

        var result = await _apiService.PostFormAsync<ApiResponseModel<string>>(
            "api/user/owner/verify", content, token);

        if (result != null && result.IsSuccess)
        {
            TempData["SuccessMessage"] = "Verification request submitted successfully.";
        }
        else
        {
            TempData["ErrorMessage"] = result?.Message ?? "Verification submission failed.";
        }

        return RedirectToAction("MyProfile");
    }
}
