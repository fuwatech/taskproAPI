namespace Suspect.TaskPro.AppCore.AppServices.AAA.Commands.VerifyLoginOtp;

using Microsoft.Extensions.Logging;
using OysterFx.AppCore.AppServices.Commands;
using OysterFx.AppCore.Shared.Commands;
using OysterFx.AppCore.Shared.Commands.Common;
using Supect.TaskPro.Infra.InternalServices.UserApiCaller.Abstractions;
using Suspect.TaskPro.AppCore.Domain.OtpCodesAggregate.Enums;
using Suspect.TaskPro.AppCore.Domain.ScoringAggregate.Enums;
using Suspect.TaskPro.AppCore.Shared.AAA.Commands.VerifyLoginOtp;
using Suspect.TaskPro.AppCore.Shared.AAA.Services;
using Suspect.TaskPro.AppCore.Shared.AAA.Services.Dtos;
using Suspect.TaskPro.AppCore.Shared.OtpCodeContracts.OtpCodes.Commands;
using Suspect.TaskPro.AppCore.Shared.ScoringContracts.UserRewards.Commands.GrantUserReward;

public class VerifyLoginOtpCommandHandler : CommandHandler<VerifyLoginOtpCommand, VerifyLoginOtpCommandResult?>
{
    private readonly IOtpCodeCommandRepository _otpCodeCommandRepository;
    private readonly IJwtTokenGeneratorService _jwtTokenGeneratorService;
    private readonly IUserService _userService;
    private readonly ICommandBus _commandBus;
    private readonly ILogger<VerifyLoginOtpCommandHandler> _logger;

    public VerifyLoginOtpCommandHandler(
        IOtpCodeCommandRepository otpCodeCommandRepository,
        IJwtTokenGeneratorService jwtTokenGeneratorService,
        IUserService userService,
        ICommandBus commandBus,
        ILogger<VerifyLoginOtpCommandHandler> logger)
    {
        _otpCodeCommandRepository = otpCodeCommandRepository;
        _jwtTokenGeneratorService = jwtTokenGeneratorService;
        _userService = userService;
        _commandBus = commandBus;
        _logger = logger;
    }

    public override async Task<CommandResult<VerifyLoginOtpCommandResult?>> Handle(VerifyLoginOtpCommand command)
    {
        VerifyLoginOtpCommandResult verifyCommandResult = new();
        var otpCode = await _otpCodeCommandRepository.GetByMobileNumberAndCode(command.MobileNumber!, command.Code!);

        if (otpCode is null || otpCode.Status != OtpStatus.Active)
        {
            verifyCommandResult.Verified = false;
            verifyCommandResult.Message = "The entered code is invalid.";
            return await OkAsync(verifyCommandResult);
        }

        var verifyResult = otpCode.Verify(command.Code!);
        if (verifyResult is null || !verifyResult.IsSuccess)
        {
            verifyCommandResult.Verified = false;
            verifyCommandResult.Message = "The entered code is invalid.";
            return await OkAsync(verifyCommandResult);
        }

        TokenResponse? tokenResponse;
        string userId;

        var userResponse = await _userService.GetUserIdByMobileNumber(new()
        {
            MobileNumber = command.MobileNumber
        });

        if (userResponse is null || string.IsNullOrWhiteSpace(userResponse.UserId))
        {
            var registeredUser = await _userService.Register(new()
            {
                MobileNumber = command.MobileNumber
            });

            if (registeredUser is null || !registeredUser.IsSuccess)
            {
                verifyCommandResult.Verified = false;
                verifyCommandResult.Message = string.IsNullOrWhiteSpace(registeredUser?.Message)
                    ? "User registration failed."
                    : $"User registration failed. {registeredUser.Message}";
                return await OkAsync(verifyCommandResult);
            }
            _logger.LogInformation(
               "befor Signup bonus grant sarted for user {UserId}",
               registeredUser.UserId);
            userId = registeredUser.UserId;
            await GrantSignupBonusAsync(userId);
          
            await GrantAffiliateBonusAsync(command.ReferrerMobileNumber, command.MobileNumber, userId);
            _logger.LogInformation(
            "after Signup bonus grant sarted for user {UserId}",
            registeredUser.UserId);
            tokenResponse = await _jwtTokenGeneratorService.AccessTokenAsync(command.MobileNumber, userId);
        }
        else
        {
            userId = userResponse.UserId!;
            tokenResponse = await _jwtTokenGeneratorService.AccessTokenAsync(command.MobileNumber, userId);
        }

        if (tokenResponse == null)
        {
            verifyCommandResult.Verified = false;
            verifyCommandResult.Message = "Token generation failed.";
            return await OkAsync(verifyCommandResult);
        }

        verifyCommandResult.Token = tokenResponse.AccessToken;
        verifyCommandResult.RefreshToken = tokenResponse.RefreshToken;
        verifyCommandResult.ExpiresIn = tokenResponse.ExpiresIn;
        verifyCommandResult.UserId = userId;
        verifyCommandResult.Verified = true;
        verifyCommandResult.Message = "Login completed successfully.";

        return await OkAsync(verifyCommandResult);
    }

    private async Task GrantSignupBonusAsync(string userId)
    {
        _logger.LogWarning(
               "Signup bonus grant sarted for user {UserId}",
               userId);
        var rewardResult = await _commandBus.SendAsync<GrantUserRewardCommand, Guid>(new GrantUserRewardCommand
        {
            UserId = userId,
            RewardType = UserRewardType.SignupBonus,
            Points = 20,
            ReferenceKey = "signup-bonus",
            Description = "20 جم برای ثبت نام به شما تعلق گرفت",
            NotificationTitle = "جم ثبت نام",
            NotificationMessage = "20 جم برای ثبت نام به شما تعلق گرفت"
        });

        if (!rewardResult.IsSuccess)
        {
            _logger.LogWarning(
                "Signup bonus grant failed for user {UserId}. Error: {Error}",
                userId,
                rewardResult.ErrorMessage);
        }
    }

    private async Task GrantAffiliateBonusAsync(string? referrerMobileNumber, string? currentMobileNumber, string registeredUserId)
    {
        if (string.IsNullOrWhiteSpace(referrerMobileNumber))
            return;

        if (string.Equals(referrerMobileNumber, currentMobileNumber, StringComparison.Ordinal))
            return;

        var referrerUser = await _userService.GetUserIdByMobileNumber(new()
        {
            MobileNumber = referrerMobileNumber
        });

        if (referrerUser is null || string.IsNullOrWhiteSpace(referrerUser.UserId))
            return;

        var rewardResult = await _commandBus.SendAsync<GrantUserRewardCommand, Guid>(new GrantUserRewardCommand
        {
            UserId = referrerUser.UserId,
            RewardType = UserRewardType.AffiliateBonus,
            Points = 50,
            ReferenceKey = $"affiliate:{registeredUserId}",
            Description = $"50 جم جهت معرفی ما دریافت کردید.",
            NotificationTitle = "امتیاز معرفی",
            NotificationMessage = "50 جم برای معرفی ما به دوستان دریافت کردید"
        });

        if (!rewardResult.IsSuccess)
        {
            _logger.LogWarning(
                "Affiliate bonus grant failed for referrer {UserId}. Error: {Error}",
                referrerUser.UserId,
                rewardResult.ErrorMessage);
        }
    }
}
