using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nestora.Application.Common;
using Nestora.Application.DTOs.User;
using Nestora.Application.Interfaces;
using System.Security.Claims;

namespace Nestora.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IValidator<UpdateProfileDto> _updateProfileValidator;
    private readonly IValidator<OwnerVerificationDto> _ownerVerificationValidator;

    public UserController(
        IUserService userService,
        IValidator<UpdateProfileDto> updateProfileValidator,
        IValidator<OwnerVerificationDto> ownerVerificationValidator)
    {
        _userService = userService;
        _updateProfileValidator = updateProfileValidator;
        _ownerVerificationValidator = ownerVerificationValidator;
    }

    [HttpGet("profile")]
    [ProducesResponseType(typeof(ApiResponse<UserProfileDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProfile()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized(ApiResponse<UserProfileDto>.Failure("Unauthorized."));

        var result = await _userService.GetProfileAsync(userId);
        if (!result.IsSuccess)
            return NotFound(result);

        return Ok(result);
    }

    [HttpPut("profile")]
    [ProducesResponseType(typeof(ApiResponse<UserProfileDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<UserProfileDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
    {
        var validationResult = await _updateProfileValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return BadRequest(ApiResponse<UserProfileDto>.Failure("Validation failed.", errors));
        }

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized(ApiResponse<UserProfileDto>.Failure("Unauthorized."));

        var result = await _userService.UpdateProfileAsync(userId, dto);
        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpPost("profile/upload-image")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UploadProfileImage(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest(ApiResponse<string>.Failure("No file uploaded."));

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized(ApiResponse<string>.Failure("Unauthorized."));

        var result = await _userService.UploadProfileImageAsync(userId, file);
        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpPost("owner/verify")]
    [Authorize(Roles = "Owner")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SubmitOwnerVerification(
        [FromForm] OwnerVerificationDto dto, IFormFile nationalIdImage)
    {
        var validationResult = await _ownerVerificationValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return BadRequest(ApiResponse<string>.Failure("Validation failed.", errors));
        }

        if (nationalIdImage == null || nationalIdImage.Length == 0)
            return BadRequest(ApiResponse<string>.Failure("National ID image is required."));

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized(ApiResponse<string>.Failure("Unauthorized."));

        var result = await _userService.SubmitOwnerVerificationAsync(userId, dto, nationalIdImage);
        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }
}
