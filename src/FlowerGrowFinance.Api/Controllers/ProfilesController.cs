using FlowerGrowFinance.Application.DTOs;
using FlowerGrowFinance.Application.Interfaces;
using FlowerGrowFinance.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FlowerGrowFinance.Api.Controllers;

/// <summary>
/// GET/PUT do perfil do usuário autenticado.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProfilesController(IProfileRepository profileRepository) : ControllerBase
{
    // GET /api/profiles/me
    [HttpGet("me")]
    [ProducesResponseType(typeof(ProfileResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMyProfile(CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var profile = await profileRepository.GetByIdAsync(userId, cancellationToken);

        if (profile is null)
        {
            // Auto-create profile se não existir (sincronização com trigger Supabase)
            var newProfile = Profile.Create(userId);
            profile = await profileRepository.AddAsync(newProfile, cancellationToken);
        }

        return Ok(MapToResponse(profile));
    }

    // PUT /api/profiles/me
    [HttpPut("me")]
    [ProducesResponseType(typeof(ProfileResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateProfileRequest request, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var profile = await profileRepository.GetByIdAsync(userId, cancellationToken);

        if (profile is null)
        {
            var newProfile = Profile.Create(userId, request.FullName, request.Currency);
            profile = await profileRepository.AddAsync(newProfile, cancellationToken);
        }
        else
        {
            profile.Update(request.FullName, request.Currency);
            profile = await profileRepository.UpdateAsync(profile, cancellationToken);
        }

        return Ok(MapToResponse(profile));
    }

    private static ProfileResponse MapToResponse(Profile p) => new(
        p.Id, p.FullName, p.Currency, p.CreatedAt, p.UpdatedAt);

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? throw new UnauthorizedAccessException("User ID not found in token."));
}
