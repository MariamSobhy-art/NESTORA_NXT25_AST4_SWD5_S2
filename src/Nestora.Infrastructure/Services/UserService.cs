using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Nestora.Application.Common;
using Nestora.Application.DTOs.User;
using Nestora.Application.Interfaces;
using Nestora.Domain.Entities;
using Nestora.Domain.Enums;

namespace Nestora.Infrastructure.Services;

public class UserService : IUserService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IMapper _mapper;
    private readonly IFileService _fileService;

    public UserService(
        UserManager<ApplicationUser> userManager,
        IMapper mapper,
        IFileService fileService)
    {
        _userManager = userManager;
        _mapper = mapper;
        _fileService = fileService;
    }

    public async Task<ApiResponse<UserProfileDto>> GetProfileAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return ApiResponse<UserProfileDto>.Failure("User not found.");

        var profile = _mapper.Map<UserProfileDto>(user);
        var roles = await _userManager.GetRolesAsync(user);
        profile.Roles = roles.ToList();

        return ApiResponse<UserProfileDto>.Success(profile, "Profile retrieved successfully.");
    }

    public async Task<ApiResponse<UserProfileDto>> UpdateProfileAsync(string userId, UpdateProfileDto dto)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return ApiResponse<UserProfileDto>.Failure("User not found.");

        user.FirstName = dto.FirstName;
        user.LastName = dto.LastName;
        user.PhoneNumber = dto.PhoneNumber;
        user.Gender = dto.Gender;
        user.DateOfBirth = dto.DateOfBirth;
        user.Address = dto.Address;
        user.UpdatedAt = DateTime.UtcNow;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description).ToList();
            return ApiResponse<UserProfileDto>.Failure("Profile update failed.", errors);
        }

        var profile = _mapper.Map<UserProfileDto>(user);
        var roles = await _userManager.GetRolesAsync(user);
        profile.Roles = roles.ToList();

        return ApiResponse<UserProfileDto>.Success(profile, "Profile updated successfully.");
    }

    public async Task<ApiResponse<string>> UploadProfileImageAsync(string userId, IFormFile file)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return ApiResponse<string>.Failure("User not found.");

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(extension))
            return ApiResponse<string>.Failure("Only image files (jpg, jpeg, png, gif) are allowed.");

        if (file.Length > 5 * 1024 * 1024)
            return ApiResponse<string>.Failure("File size must not exceed 5MB.");

        if (!string.IsNullOrEmpty(user.ProfileImageUrl))
            _fileService.DeleteFile(user.ProfileImageUrl);

        var imageUrl = await _fileService.UploadFileAsync(file, "profile-images");
        user.ProfileImageUrl = imageUrl;
        user.UpdatedAt = DateTime.UtcNow;

        await _userManager.UpdateAsync(user);

        return ApiResponse<string>.Success(imageUrl, "Profile image uploaded successfully.");
    }

    public async Task<ApiResponse<string>> SubmitOwnerVerificationAsync(
        string userId, OwnerVerificationDto dto, IFormFile nationalIdImage)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return ApiResponse<string>.Failure("User not found.");

        var roles = await _userManager.GetRolesAsync(user);
        if (!roles.Contains("Owner"))
            return ApiResponse<string>.Failure("Only owners can submit verification requests.");

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".pdf" };
        var extension = Path.GetExtension(nationalIdImage.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(extension))
            return ApiResponse<string>.Failure("Only image files (jpg, jpeg, png) and PDF are allowed.");

        if (nationalIdImage.Length > 10 * 1024 * 1024)
            return ApiResponse<string>.Failure("File size must not exceed 10MB.");

        if (!string.IsNullOrEmpty(user.NationalIdImageUrl))
            _fileService.DeleteFile(user.NationalIdImageUrl);

        var imageUrl = await _fileService.UploadFileAsync(nationalIdImage, "national-ids");

        user.NationalIdNumber = dto.NationalIdNumber;
        user.NationalIdImageUrl = imageUrl;
        user.VerificationStatus = VerificationStatus.Pending;
        user.UpdatedAt = DateTime.UtcNow;

        await _userManager.UpdateAsync(user);

        return ApiResponse<string>.Success("Verification request submitted successfully.",
            "Verification request submitted.");
    }
}
