using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nestora.Application.DTOs.Subscription;
using Nestora.Application.Interfaces;
using System.Security.Claims;

namespace Nestora.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubscriptionController : ControllerBase
{
    private readonly ISubscriptionService _subscriptionService;

    public SubscriptionController(ISubscriptionService subscriptionService)
    {
        _subscriptionService = subscriptionService;
    }

    [HttpGet("packages")]
    public async Task<IActionResult> GetPackages()
    {
        var result = await _subscriptionService.GetPackagesAsync();
        if (result.IsSuccess)
            return Ok(result);
        return BadRequest(result);
    }

    [Authorize]
    [HttpGet("my")]
    public async Task<IActionResult> GetMySubscription()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var result = await _subscriptionService.GetUserSubscriptionAsync(userId);
        if (result.IsSuccess)
            return Ok(result);
        return NotFound(result);
    }

    [Authorize(Roles = "Owner")]
    [HttpPost("subscribe")]
    public async Task<IActionResult> Subscribe([FromBody] SubscribeDto dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var result = await _subscriptionService.SubscribeAsync(userId, dto.SubscriptionPackageId);
        if (result.IsSuccess)
            return Ok(result);
        return BadRequest(result);
    }

    [Authorize(Roles = "Owner")]
    [HttpPost("renew")]
    public async Task<IActionResult> Renew()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var result = await _subscriptionService.RenewSubscriptionAsync(userId);
        if (result.IsSuccess)
            return Ok(result);
        return BadRequest(result);
    }
}
