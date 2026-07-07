using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nestora.Application.Common;
using Nestora.Application.DTOs.Property;
using Nestora.Application.Interfaces;
using System.Security.Claims;
using System.Text.Json;

namespace Nestora.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PropertyController : ControllerBase
{
    private readonly IPropertyService _propertyService;
    private readonly IValidator<CreateListingDto> _createValidator;
    private readonly IValidator<UpdateListingDto> _updateValidator;

    public PropertyController(
        IPropertyService propertyService,
        IValidator<CreateListingDto> createValidator,
        IValidator<UpdateListingDto> updateValidator)
    {
        _propertyService = propertyService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories()
    {
        var result = await _propertyService.GetCategoriesAsync();
        return Ok(result);
    }

    [HttpGet("types")]
    public async Task<IActionResult> GetTypes()
    {
        var result = await _propertyService.GetTypesAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _propertyService.GetListingByIdAsync(id);
        if (result.IsSuccess)
            return Ok(result);
        return NotFound(result);
    }

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] PropertySearchFilterDto filter)
    {
        var result = await _propertyService.GetFilteredListingsAsync(filter);
        return Ok(result);
    }

    [Authorize]
    [HttpGet("my")]
    public async Task<IActionResult> GetMyListings()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var result = await _propertyService.GetOwnerListingsAsync(userId);
        return Ok(result);
    }

    [Authorize(Roles = "Owner")]
    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Create([FromForm] string data, [FromForm] List<IFormFile> images)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        CreateListingDto dto;
        try
        {
            dto = JsonSerializer.Deserialize<CreateListingDto>(data, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        }
        catch (Exception)
        {
            return BadRequest(ApiResponse<PropertyListingDto>.Failure("Invalid JSON format in data parameter."));
        }

        if (dto == null)
            return BadRequest(ApiResponse<PropertyListingDto>.Failure("Invalid listing request data."));

        var valResult = await _createValidator.ValidateAsync(dto);
        if (!valResult.IsValid)
        {
            return BadRequest(ApiResponse<PropertyListingDto>.Failure("Validation failed.", 
                valResult.Errors.Select(e => e.ErrorMessage).ToList()));
        }

        var result = await _propertyService.CreateListingAsync(userId, dto, images);
        if (result.IsSuccess)
            return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result);
        
        return BadRequest(result);
    }

    [Authorize(Roles = "Owner")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateListingDto dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var valResult = await _updateValidator.ValidateAsync(dto);
        if (!valResult.IsValid)
        {
            return BadRequest(ApiResponse<PropertyListingDto>.Failure("Validation failed.", 
                valResult.Errors.Select(e => e.ErrorMessage).ToList()));
        }

        var result = await _propertyService.UpdateListingAsync(id, userId, dto);
        if (result.IsSuccess)
            return Ok(result);

        return BadRequest(result);
    }

    [Authorize(Roles = "Owner")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var result = await _propertyService.DeleteListingAsync(id, userId);
        if (result.IsSuccess)
            return Ok(result);

        return BadRequest(result);
    }

    [Authorize(Roles = "Owner")]
    [HttpPost("{id}/pause")]
    public async Task<IActionResult> Pause(int id)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var result = await _propertyService.PauseListingAsync(id, userId);
        if (result.IsSuccess)
            return Ok(result);

        return BadRequest(result);
    }

    [Authorize(Roles = "Owner")]
    [HttpPost("{id}/republish")]
    public async Task<IActionResult> Republish(int id)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var result = await _propertyService.RepublishListingAsync(id, userId);
        if (result.IsSuccess)
            return Ok(result);

        return BadRequest(result);
    }

    [Authorize(Roles = "Owner")]
    [HttpPost("{id}/images")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadImages(int id, [FromForm] List<IFormFile> images)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var result = await _propertyService.UploadListingImagesAsync(id, userId, images);
        if (result.IsSuccess)
            return Ok(result);

        return BadRequest(result);
    }

    [Authorize(Roles = "Owner")]
    [HttpDelete("{id}/images/{imageId}")]
    public async Task<IActionResult> DeleteImage(int id, int imageId)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var result = await _propertyService.DeleteListingImageAsync(id, imageId, userId);
        if (result.IsSuccess)
            return Ok(result);

        return BadRequest(result);
    }

    [Authorize(Roles = "Owner")]
    [HttpPut("{id}/images/{imageId}/main")]
    public async Task<IActionResult> SetMainImage(int id, int imageId)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var result = await _propertyService.SetMainImageAsync(id, imageId, userId);
        if (result.IsSuccess)
            return Ok(result);

        return BadRequest(result);
    }

    [Authorize(Roles = "Owner")]
    [HttpPut("{id}/beds/{bedId}/availability")]
    public async Task<IActionResult> ChangeBedAvailability(int id, int bedId, [FromBody] bool isAvailable)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var result = await _propertyService.ChangeBedAvailabilityAsync(id, bedId, isAvailable, userId);
        if (result.IsSuccess)
            return Ok(result);

        return BadRequest(result);
    }
}
