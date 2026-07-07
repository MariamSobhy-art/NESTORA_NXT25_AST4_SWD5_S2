using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nestora.Application.Common;
using Nestora.Application.DTOs.Property;
using Nestora.Application.DTOs.Subscription;
using Nestora.Web.Models;
using Nestora.Web.Models.Property;
using Nestora.Web.Services;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Nestora.Web.Controllers;

public class PropertyController : Controller
{
    private readonly IApiService _apiService;

    public PropertyController(IApiService apiService)
    {
        _apiService = apiService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(PropertySearchFilterDto filter)
    {
        filter ??= new PropertySearchFilterDto();
        
        // Fetch Categories
        var catRes = await _apiService.GetAsync<ApiResponseModel<List<PropertyCategoryDto>>>("api/property/categories");
        var categories = catRes?.IsSuccess == true ? catRes.Data : new List<PropertyCategoryDto>();

        // Fetch Types
        var typeRes = await _apiService.GetAsync<ApiResponseModel<List<PropertyTypeDto>>>("api/property/types");
        var types = typeRes?.IsSuccess == true ? typeRes.Data : new List<PropertyTypeDto>();

        // Construct Query String for Search API
        var queryParams = new List<string>();
        if (filter.CategoryId.HasValue) queryParams.Add($"categoryId={filter.CategoryId}");
        if (filter.PropertyTypeId.HasValue) queryParams.Add($"propertyTypeId={filter.PropertyTypeId}");
        if (filter.ListingType.HasValue) queryParams.Add($"listingType={(int)filter.ListingType}");
        if (!string.IsNullOrEmpty(filter.Governorate)) queryParams.Add($"governorate={Uri.EscapeDataString(filter.Governorate)}");
        if (!string.IsNullOrEmpty(filter.City)) queryParams.Add($"city={Uri.EscapeDataString(filter.City)}");
        if (!string.IsNullOrEmpty(filter.District)) queryParams.Add($"district={Uri.EscapeDataString(filter.District)}");
        if (filter.MinPrice.HasValue) queryParams.Add($"minPrice={filter.MinPrice}");
        if (filter.MaxPrice.HasValue) queryParams.Add($"maxPrice={filter.MaxPrice}");
        if (filter.Rooms.HasValue) queryParams.Add($"rooms={filter.Rooms}");
        if (filter.Bathrooms.HasValue) queryParams.Add($"bathrooms={filter.Bathrooms}");
        if (filter.BedsCount.HasValue) queryParams.Add($"bedsCount={filter.BedsCount}");
        if (filter.Gender.HasValue) queryParams.Add($"gender={(int)filter.Gender}");
        if (filter.IsAvailable.HasValue) queryParams.Add($"isAvailable={filter.IsAvailable.Value.ToString().ToLower()}");
        if (!string.IsNullOrEmpty(filter.NearbyUniversity)) queryParams.Add($"nearbyUniversity={Uri.EscapeDataString(filter.NearbyUniversity)}");
        if (!string.IsNullOrEmpty(filter.SearchTerm)) queryParams.Add($"searchTerm={Uri.EscapeDataString(filter.SearchTerm)}");
        if (!string.IsNullOrEmpty(filter.SortBy)) queryParams.Add($"sortBy={filter.SortBy}");
        queryParams.Add($"pageNumber={filter.PageNumber}");
        queryParams.Add($"pageSize={filter.PageSize}");

        var query = string.Join("&", queryParams);
        var endpoint = $"api/property?{query}";

        var searchRes = await _apiService.GetAsync<ApiResponseModel<PaginatedResultDto<PropertyListingDto>>>(endpoint);
        var searchResult = searchRes?.IsSuccess == true ? searchRes.Data : new PaginatedResultDto<PropertyListingDto>();

        var viewModel = new SearchListingsViewModel
        {
            Filter = filter,
            Result = searchResult ?? new PaginatedResultDto<PropertyListingDto>(),
            Categories = categories ?? new List<PropertyCategoryDto>(),
            Types = types ?? new List<PropertyTypeDto>()
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var res = await _apiService.GetAsync<ApiResponseModel<PropertyListingDto>>($"api/property/{id}");
        if (res == null || !res.IsSuccess)
        {
            TempData["ErrorMessage"] = res?.Message ?? "Listing not found.";
            return RedirectToAction(nameof(Index));
        }

        var viewModel = new PropertyDetailsViewModel
        {
            Listing = res.Data!
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> MyListings()
    {
        var token = Request.Cookies["NestoraToken"];
        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Account");

        var res = await _apiService.GetAsync<ApiResponseModel<List<PropertyListingDto>>>("api/property/my", token);
        var listings = res?.IsSuccess == true ? res.Data : new List<PropertyListingDto>();

        return View(listings);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var token = Request.Cookies["NestoraToken"];
        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Account");

        // Verify active subscription before loading form
        var subResult = await _apiService.GetAsync<ApiResponseModel<UserSubscriptionDto>>("api/subscription/my", token);
        if (subResult == null || !subResult.IsSuccess || !subResult.Data!.IsActive)
        {
            TempData["ErrorMessage"] = "An active subscription is required to publish listings. Please subscribe first.";
            return RedirectToAction("Index", "Subscription");
        }

        var catRes = await _apiService.GetAsync<ApiResponseModel<List<PropertyCategoryDto>>>("api/property/categories");
        var typeRes = await _apiService.GetAsync<ApiResponseModel<List<PropertyTypeDto>>>("api/property/types");

        var viewModel = new ListingFormViewModel
        {
            IsEdit = false,
            Categories = catRes?.IsSuccess == true ? catRes.Data! : new(),
            Types = typeRes?.IsSuccess == true ? typeRes.Data! : new()
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ListingFormViewModel model, List<IFormFile> images)
    {
        var token = Request.Cookies["NestoraToken"];
        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Account");

        if (images == null || images.Count < 3)
        {
            ModelState.AddModelError(string.Empty, "At least 3 images are required.");
        }

        if (!ModelState.IsValid)
        {
            var catRes = await _apiService.GetAsync<ApiResponseModel<List<PropertyCategoryDto>>>("api/property/categories");
            var typeRes = await _apiService.GetAsync<ApiResponseModel<List<PropertyTypeDto>>>("api/property/types");
            model.Categories = catRes?.IsSuccess == true ? catRes.Data! : new();
            model.Types = typeRes?.IsSuccess == true ? typeRes.Data! : new();
            model.IsEdit = false;
            return View(model);
        }

        // Prepare Multipart Form Content
        var content = new MultipartFormDataContent();
        
        // Serialize listing data DTO to JSON
        var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        var jsonStr = JsonSerializer.Serialize(model.CreateDto, jsonOptions);
        content.Add(new StringContent(jsonStr), "data");

        // Add files
        foreach (var img in images!)
        {
            if (img.Length > 0)
            {
                var streamContent = new StreamContent(img.OpenReadStream());
                streamContent.Headers.ContentType = new MediaTypeHeaderValue(img.ContentType);
                content.Add(streamContent, "images", img.FileName);
            }
        }

        var res = await _apiService.PostFormAsync<ApiResponseModel<PropertyListingDto>>("api/property", content, token);

        if (res != null && res.IsSuccess)
        {
            TempData["SuccessMessage"] = "Property listing created successfully.";
            return RedirectToAction(nameof(MyListings));
        }

        if (res?.Errors?.Any() == true)
        {
            foreach (var err in res.Errors)
                ModelState.AddModelError(string.Empty, err);
        }
        else
        {
            ModelState.AddModelError(string.Empty, res?.Message ?? "Failed to create listing.");
        }

        var categories = await _apiService.GetAsync<ApiResponseModel<List<PropertyCategoryDto>>>("api/property/categories");
        var types = await _apiService.GetAsync<ApiResponseModel<List<PropertyTypeDto>>>("api/property/types");
        model.Categories = categories?.IsSuccess == true ? categories.Data! : new();
        model.Types = types?.IsSuccess == true ? types.Data! : new();
        model.IsEdit = false;
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var token = Request.Cookies["NestoraToken"];
        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Account");

        var res = await _apiService.GetAsync<ApiResponseModel<PropertyListingDto>>($"api/property/{id}");
        if (res == null || !res.IsSuccess)
        {
            TempData["ErrorMessage"] = "Listing not found.";
            return RedirectToAction(nameof(MyListings));
        }

        var listing = res.Data!;
        var catRes = await _apiService.GetAsync<ApiResponseModel<List<PropertyCategoryDto>>>("api/property/categories");
        var typeRes = await _apiService.GetAsync<ApiResponseModel<List<PropertyTypeDto>>>("api/property/types");

        // Map existing data to Update DTO
        var updateDto = new UpdateListingDto
        {
            Title = listing.Title,
            Description = listing.Description,
            ListingType = listing.ListingType,
            Price = listing.Price,
            Governorate = listing.Governorate,
            City = listing.City,
            District = listing.District,
            FullAddress = listing.FullAddress,
            Area = listing.Area,
            Floor = listing.Floor,
            TotalFloors = listing.TotalFloors,
            Rooms = listing.Rooms,
            Bathrooms = listing.Bathrooms,
            YearBuilt = listing.YearBuilt,
            PropertyCategoryId = listing.PropertyCategoryId,
            PropertyTypeId = listing.PropertyTypeId,
            GenderAssignment = listing.GenderAssignment,
            SharingType = listing.SharingType,
            NearbyUniversity = listing.NearbyUniversity,
            Utilities = listing.Utilities,
            Beds = listing.Beds.Select(b => new CreateStudentHousingBedDto { BedNumber = b.BedNumber, BedPrice = b.BedPrice }).ToList()
        };

        var viewModel = new ListingFormViewModel
        {
            IsEdit = true,
            ListingId = listing.Id,
            UpdateDto = updateDto,
            Categories = catRes?.IsSuccess == true ? catRes.Data! : new(),
            Types = typeRes?.IsSuccess == true ? typeRes.Data! : new(),
            ExistingImages = listing.Images
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ListingFormViewModel model)
    {
        var token = Request.Cookies["NestoraToken"];
        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Account");

        if (!ModelState.IsValid)
        {
            var catRes = await _apiService.GetAsync<ApiResponseModel<List<PropertyCategoryDto>>>("api/property/categories");
            var typeRes = await _apiService.GetAsync<ApiResponseModel<List<PropertyTypeDto>>>("api/property/types");
            model.Categories = catRes?.IsSuccess == true ? catRes.Data! : new();
            model.Types = typeRes?.IsSuccess == true ? typeRes.Data! : new();
            model.IsEdit = true;
            model.ListingId = id;
            return View(model);
        }

        var res = await _apiService.PutAsync<ApiResponseModel<PropertyListingDto>>($"api/property/{id}", model.UpdateDto, token);

        if (res != null && res.IsSuccess)
        {
            TempData["SuccessMessage"] = "Property listing updated successfully.";
            return RedirectToAction(nameof(MyListings));
        }

        if (res?.Errors?.Any() == true)
        {
            foreach (var err in res.Errors)
                ModelState.AddModelError(string.Empty, err);
        }
        else
        {
            ModelState.AddModelError(string.Empty, res?.Message ?? "Failed to update listing.");
        }

        var categories = await _apiService.GetAsync<ApiResponseModel<List<PropertyCategoryDto>>>("api/property/categories");
        var types = await _apiService.GetAsync<ApiResponseModel<List<PropertyTypeDto>>>("api/property/types");
        model.Categories = categories?.IsSuccess == true ? categories.Data! : new();
        model.Types = types?.IsSuccess == true ? types.Data! : new();
        model.IsEdit = true;
        model.ListingId = id;
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var token = Request.Cookies["NestoraToken"];
        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Account");

        var res = await _apiService.DeleteAsync<ApiResponseModel<string>>($"api/property/{id}", token);
        if (res != null && res.IsSuccess)
        {
            TempData["SuccessMessage"] = "Listing deleted successfully.";
        }
        else
        {
            TempData["ErrorMessage"] = res?.Message ?? "Failed to delete listing.";
        }

        return RedirectToAction(nameof(MyListings));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Pause(int id)
    {
        var token = Request.Cookies["NestoraToken"];
        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Account");

        var res = await _apiService.PostAsync<ApiResponseModel<string>>($"api/property/{id}/pause", new { }, token);
        if (res != null && res.IsSuccess)
        {
            TempData["SuccessMessage"] = "Listing paused successfully.";
        }
        else
        {
            TempData["ErrorMessage"] = res?.Message ?? "Failed to pause listing.";
        }

        return RedirectToAction(nameof(MyListings));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Republish(int id)
    {
        var token = Request.Cookies["NestoraToken"];
        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Account");

        var res = await _apiService.PostAsync<ApiResponseModel<string>>($"api/property/{id}/republish", new { }, token);
        if (res != null && res.IsSuccess)
        {
            TempData["SuccessMessage"] = "Listing republished successfully.";
        }
        else
        {
            TempData["ErrorMessage"] = res?.Message ?? "Failed to republish listing.";
        }

        return RedirectToAction(nameof(MyListings));
    }

    [HttpGet]
    public async Task<IActionResult> ManageStudentHousing(int id)
    {
        var token = Request.Cookies["NestoraToken"];
        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Account");

        var res = await _apiService.GetAsync<ApiResponseModel<PropertyListingDto>>($"api/property/{id}", token);
        if (res == null || !res.IsSuccess || res.Data!.PropertyTypeId != 5)
        {
            TempData["ErrorMessage"] = "Student housing management is only available for student housing listings.";
            return RedirectToAction(nameof(MyListings));
        }

        return View(res.Data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeBedAvailability(int id, int bedId, bool isAvailable)
    {
        var token = Request.Cookies["NestoraToken"];
        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Account");

        var res = await _apiService.PutAsync<ApiResponseModel<string>>($"api/property/{id}/beds/{bedId}/availability", isAvailable, token);
        if (res != null && res.IsSuccess)
        {
            TempData["SuccessMessage"] = "Bed availability updated successfully.";
        }
        else
        {
            TempData["ErrorMessage"] = res?.Message ?? "Failed to update bed availability.";
        }

        return RedirectToAction(nameof(ManageStudentHousing), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetMainImage(int id, int imageId)
    {
        var token = Request.Cookies["NestoraToken"];
        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Account");

        var res = await _apiService.PutAsync<ApiResponseModel<string>>($"api/property/{id}/images/{imageId}/main", new { }, token);
        if (res != null && res.IsSuccess)
        {
            TempData["SuccessMessage"] = "Main image updated successfully.";
        }
        else
        {
            TempData["ErrorMessage"] = res?.Message ?? "Failed to update main image.";
        }

        return RedirectToAction(nameof(Edit), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteImage(int id, int imageId)
    {
        var token = Request.Cookies["NestoraToken"];
        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Account");

        var res = await _apiService.DeleteAsync<ApiResponseModel<string>>($"api/property/{id}/images/{imageId}", token);
        if (res != null && res.IsSuccess)
        {
            TempData["SuccessMessage"] = "Image deleted successfully.";
        }
        else
        {
            TempData["ErrorMessage"] = res?.Message ?? "Failed to delete image.";
        }

        return RedirectToAction(nameof(Edit), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadImages(int id, List<IFormFile> images)
    {
        var token = Request.Cookies["NestoraToken"];
        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Account");

        if (images == null || images.Count == 0)
        {
            TempData["ErrorMessage"] = "Please select at least one image to upload.";
            return RedirectToAction(nameof(Edit), new { id });
        }

        var content = new MultipartFormDataContent();
        foreach (var img in images)
        {
            if (img.Length > 0)
            {
                var streamContent = new StreamContent(img.OpenReadStream());
                streamContent.Headers.ContentType = new MediaTypeHeaderValue(img.ContentType);
                content.Add(streamContent, "images", img.FileName);
            }
        }

        var res = await _apiService.PostFormAsync<ApiResponseModel<string>>($"api/property/{id}/images", content, token);
        if (res != null && res.IsSuccess)
        {
            TempData["SuccessMessage"] = "Images uploaded successfully.";
        }
        else
        {
            TempData["ErrorMessage"] = res?.Message ?? "Failed to upload images.";
        }

        return RedirectToAction(nameof(Edit), new { id });
    }
}
