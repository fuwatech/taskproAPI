namespace Suspect.TaskPro.Endpoints.Api.Auth;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OysterFx.Endpoints.Api.Controllers;
using OysterFx.Infra.Auth.UserServices;
using Supect.TaskPro.Infra.InternalServices.FileApiCaller.Abstractions;
using Supect.TaskPro.Infra.InternalServices.FileApiCaller.Models.Commands;
using Supect.TaskPro.Infra.InternalServices.UserApiCaller.Abstractions;
using Supect.TaskPro.Infra.InternalServices.UserApiCaller.Models.Commands;
using UpdateUserProfileCommandRequest = Supect.TaskPro.Infra.InternalServices.UserApiCaller.Models.Commands.UpdateUserProfileRequest;
using Suspect.TaskPro.AppCore.Shared.AAA.Commands.GenerateRefreshToken;
using Suspect.TaskPro.AppCore.Shared.AAA.Commands.LoginByOtp;
using Suspect.TaskPro.AppCore.Shared.AAA.Commands.VerifyLoginOtp;
using Suspect.TaskPro.AppCore.Shared.AAA.Services.Dtos;

[Route("api/auth")]
[ApiController]
public class AuthController : OysterFxController
{
    private readonly IUserService _userService;
    private readonly IUserInfoService _userInfoService;
    private readonly IFileService _fileService;

    public AuthController(IUserService userService, IUserInfoService userInfoService, IFileService fileService)
    {
        _userService = userService;
        _userInfoService = userInfoService;
        _fileService = fileService;
    }

    [HttpPost("login/otp")]
    public async Task<IActionResult> LoginByOtp([FromBody] LoginByOtpCommand request)
           => await SendCommand<LoginByOtpCommand, LoginByOtpCommandResult?>(
               LoginByOtpCommand.CreateInstance(request.MobileNumber));

    [HttpPost("login/otp/{mobileNumber}/verify")]
    public async Task<IActionResult> VerifyOtpLogin(
        [FromRoute] string mobileNumber,
        [FromBody] VerifyOtpLoginRequest request)
        => await SendCommand<VerifyLoginOtpCommand, VerifyLoginOtpCommandResult?>(
            VerifyLoginOtpCommand.CreateInstance(
                mobileNumber,
                request.Code,
                request.ReferrerMobileNumber));

    [Authorize]
    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        var userId = _userInfoService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var response = await _userService.GetUserById(new GetUserByIdRequest
        {
            UserId = userId
        });

        if (!response.IsSuccess)
            return NotFound(response);

        return Ok(response);
    }

    [Authorize]
    [HttpPost("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
    {
        var userId = _userInfoService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var response = await _userService.UpdateUserProfile(new UpdateUserProfileCommandRequest
        {
            UserId = userId,
            DisplayName = request.DisplayName,
            ProfileImageUrl = request.ProfileImageUrl
        });

        if (!response.IsSuccess)
            return BadRequest(response);

        return Ok(response);
    }

    [Authorize]
    [HttpPost("profile/avatar")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(10 * 1024 * 1024)]
    public async Task<IActionResult> UpdateProfileAvatar([FromForm] UpdateProfileWithAvatarRequest request)
    {
        var userId = _userInfoService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        if (request.ProfileImage is null)
        {
            return BadRequest(new UpdateProfileAvatarResponse
            {
                IsSuccess = false,
                Message = "Profile image is required."
            });
        }

        await using var stream = new MemoryStream();
        await request.ProfileImage.CopyToAsync(stream);

        var uploadResponse = await _fileService.UploadProfileImage(new UploadProfileImageRequest
        {
            FileName = request.ProfileImage.FileName,
            ContentType = string.IsNullOrWhiteSpace(request.ProfileImage.ContentType)
                ? "application/octet-stream"
                : request.ProfileImage.ContentType,
            FileContent = stream.ToArray(),
            UserId = userId
        });

        if (!uploadResponse.IsSuccess || string.IsNullOrWhiteSpace(uploadResponse.FileUrl))
        {
            return BadRequest(new UpdateProfileAvatarResponse
            {
                IsSuccess = false,
                Message = uploadResponse.Message ?? "Failed to upload profile image."
            });
        }

        var response = await _userService.UpdateUserProfile(new UpdateUserProfileCommandRequest
        {
            UserId = userId,
            ProfileImageUrl = uploadResponse.FileUrl
        });

        if (!response.IsSuccess)
        {
            return BadRequest(new UpdateProfileAvatarResponse
            {
                IsSuccess = false,
                Message = response.Message ?? "Failed to update profile image."
            });
        }

        return Ok(new UpdateProfileAvatarResponse
        {
            IsSuccess = true,
            ProfileImageUrl = uploadResponse.FileUrl
        });
    }

    [HttpPost("token/refresh")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        var refreshTokenCommand = new GenerateRefreshTokenCommand()
        {
            MobileNumber = request.MobileNumber?.Trim() ?? string.Empty,
            RefreshToken = request.RefreshToken?.Trim() ?? string.Empty,
            UserId = request.UserId?.Trim() ?? string.Empty
        };

        return await SendCommand<GenerateRefreshTokenCommand, TokenResponse?>(refreshTokenCommand);
    }
}
