using Microsoft.AspNetCore.Http;
using Nestora.Application.Common;
using Nestora.Application.DTOs.User;

namespace Nestora.Application.Interfaces;

public interface IUserService
{
    Task<ApiResponse<UserProfileDto>> GetProfileAsync(string userId);
    Task<ApiResponse<UserProfileDto>> UpdateProfileAsync(string userId, UpdateProfileDto dto);
    Task<ApiResponse<string>> UploadProfileImageAsync(string userId, IFormFile file);
    Task<ApiResponse<string>> SubmitOwnerVerificationAsync(string userId, OwnerVerificationDto dto, IFormFile nationalIdImage);
}
