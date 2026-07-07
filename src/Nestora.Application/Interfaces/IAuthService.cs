using Nestora.Application.Common;
using Nestora.Application.DTOs.Auth;

namespace Nestora.Application.Interfaces;

public interface IAuthService
{
    Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterDto dto);
    Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto);
    Task<ApiResponse<string>> LogoutAsync(string userId);
    Task<ApiResponse<AuthResponseDto>> RefreshTokenAsync(RefreshTokenDto dto);
    Task<ApiResponse<string>> ForgotPasswordAsync(ForgotPasswordDto dto);
    Task<ApiResponse<string>> ResetPasswordAsync(ResetPasswordDto dto);
    Task<ApiResponse<string>> ChangePasswordAsync(string userId, ChangePasswordDto dto);
    Task<ApiResponse<AuthResponseDto>> GetCurrentUserAsync(string userId);
}
