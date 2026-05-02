namespace Supect.TaskPro.Endpoints.Auth.Api.Controllers;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OysterFx.Endpoints.Api.Controllers;
using Supect.TaskPro.Endpoints.Auth.Api.Data;
using Supect.TaskPro.Endpoints.Auth.Api.Models;
using Supect.TaskPro.Infra.InternalServices.UserApiCaller.Models.Commands;
using Supect.TaskPro.Infra.InternalServices.UserApiCaller.Models.Queries.GetUsersBatch;
using Suspect.TaskPro.AppCore.Shared.AAA.Commands.GenerateRefreshToken;
using Suspect.TaskPro.AppCore.Shared.AAA.Services.Dtos;
using UpdateUserProfileBodyRequest = Supect.TaskPro.Endpoints.Auth.Api.Models.UpdateUserProfileRequest;

[ApiController]
[Route("api/[controller]")]
public class AuthController : OysterFxController
{
    private readonly UserManager<AppUser> _userManager;

    public AuthController(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        var existing = await _userManager.Users
            .FirstOrDefaultAsync(u => u.MobileNumber == request.MobileNumber, cancellationToken);

        if (existing != null)
            return BadRequest(new[] { "Mobile number already exists." });

        var user = new AppUser
        {
            MobileNumber = request.MobileNumber,
            UserName = request.MobileNumber,
            PhoneNumber = request.MobileNumber,
            PhoneNumberConfirmed = true
        };

        var result = await _userManager.CreateAsync(user);

        if (!result.Succeeded)
            return BadRequest(result.Errors.Select(x => x.Description).ToList());

        return Ok(new RegisterUserResponse { UserId = user.Id, IsSuccess = true });
    }

    [HttpGet("by-mobile/{mobileNumber}")]
    public async Task<IActionResult> GetUserIdByMobile(string mobileNumber)
    {
        var user = await _userManager.Users.FirstOrDefaultAsync(u => u.MobileNumber == mobileNumber);

        if (user == null)
            return NotFound("User not found.");

        return Ok(new UserIdResponse(user.Id));
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetUserById(string userId, CancellationToken cancellationToken)
    {
        var user = await _userManager.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user == null)
        {
            return NotFound(new GetUserByIdResponse
            {
                UserId = userId,
                IsSuccess = false,
                Message = "User not found."
            });
        }

        return Ok(new GetUserByIdResponse
        {
            UserId = user.Id,
            MobileNumber = user.MobileNumber,
            DisplayName = user.DisplayName,
            ProfileImageUrl = user.ProfileImageUrl,
            IsSuccess = true
        });
    }

    [HttpPost("user/{userId}/profile")]
    public async Task<IActionResult> UpdateUserProfile(string userId, [FromBody] UpdateUserProfileBodyRequest request, CancellationToken cancellationToken)
    {
        var user = await _userManager.Users
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user == null)
        {
            return NotFound(new UpdateUserProfileResponse
            {
                UserId = userId,
                IsSuccess = false,
                Message = "User not found."
            });
        }

        // Partial update behavior:
        // null => keep existing value, empty/whitespace => clear value.
        if (request.DisplayName is not null)
            user.DisplayName = string.IsNullOrWhiteSpace(request.DisplayName) ? null : request.DisplayName.Trim();

        if (request.ProfileImageUrl is not null)
            user.ProfileImageUrl = string.IsNullOrWhiteSpace(request.ProfileImageUrl) ? null : request.ProfileImageUrl.Trim();

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            return BadRequest(new UpdateUserProfileResponse
            {
                UserId = userId,
                IsSuccess = false,
                Message = string.Join(", ", result.Errors.Select(x => x.Description))
            });
        }

        return Ok(new UpdateUserProfileResponse
        {
            UserId = user.Id,
            DisplayName = user.DisplayName,
            ProfileImageUrl = user.ProfileImageUrl,
            IsSuccess = true
        });
    }

    [HttpGet("getUsers/{page}")]
    public async Task<IActionResult> getUsers(int page)
    {
        int batchSize = 5000;
        var userIds = await _userManager.Users
            .OrderBy(u => u.Id)
            .Skip(page * batchSize)
            .Take(batchSize)
            .Select(u => u.Id.ToString())
            .ToListAsync();

        return Ok(new GetUsersBatchResponse { UserIds = userIds, IsSuccess = true });
    }

    [HttpGet("users/search")]
    public async Task<IActionResult> SearchUsers([FromQuery] SearchUsersRequest request)
    {
        var page = request.Page <= 0 ? 1 : request.Page;
        var pageSize = request.PageSize <= 0 ? 50 : Math.Min(request.PageSize, 200);

        var users = _userManager.Users.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.UserId))
            users = users.Where(x => x.Id == request.UserId);

        if (!string.IsNullOrWhiteSpace(request.MobileNumber))
            users = users.Where(x => x.MobileNumber.Contains(request.MobileNumber));

        var result = await users
            .OrderBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new SearchUsersResponseItem
            {
                UserId = x.Id,
                MobileNumber = x.MobileNumber
            })
            .ToListAsync();

        return Ok(new SearchUsersResponse
        {
            Users = result,
            IsSuccess = true
        });
    }

    [HttpPost("users/by-ids")]
    public async Task<IActionResult> GetUsersByIds([FromBody] GetUsersByIdsRequest request)
    {
        var userIds = request.UserIds
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct()
            .ToList();

        if (userIds.Count == 0)
        {
            return Ok(new GetUsersByIdsResponse
            {
                Users = [],
                IsSuccess = true
            });
        }

        var users = await _userManager.Users
            .Where(x => userIds.Contains(x.Id))
            .Select(x => new GetUsersByIdsResponseItem
            {
                UserId = x.Id,
                MobileNumber = x.MobileNumber
            })
            .ToListAsync();

        return Ok(new GetUsersByIdsResponse
        {
            Users = users,
            IsSuccess = true
        });
    }
}



