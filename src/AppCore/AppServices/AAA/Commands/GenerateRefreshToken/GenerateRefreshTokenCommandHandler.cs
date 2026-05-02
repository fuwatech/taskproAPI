namespace Suspect.TaskPro.AppCore.AppServices.AAA.Commands.GenerateRefreshToken;

using Microsoft.Extensions.Logging;
using OysterFx.AppCore.AppServices.Commands;
using OysterFx.AppCore.Shared.Commands.Common;
using Suspect.TaskPro.AppCore.Shared.AAA.Commands;
using Suspect.TaskPro.AppCore.Shared.AAA.Commands.GenerateRefreshToken;
using Suspect.TaskPro.AppCore.Shared.AAA.Services;
using Suspect.TaskPro.AppCore.Shared.AAA.Services.Dtos;

public class GenerateRefreshTokenCommandHandler : CommandHandler<GenerateRefreshTokenCommand, TokenResponse?>
{
    private readonly IJwtTokenGeneratorService _jwtTokenGeneratorService;
    private readonly IRefreshTokenCommandRepository _refreshTokenCommandRepository;
    private readonly ILogger<GenerateRefreshTokenCommandHandler> _logger;

    public GenerateRefreshTokenCommandHandler(
        IJwtTokenGeneratorService jwtTokenGeneratorService,
        IRefreshTokenCommandRepository refreshTokenCommandRepository,
        ILogger<GenerateRefreshTokenCommandHandler> logger)
    {
        _jwtTokenGeneratorService = jwtTokenGeneratorService;
        _refreshTokenCommandRepository = refreshTokenCommandRepository;
        _logger = logger;
    }

    public override async Task<CommandResult<TokenResponse?>> Handle(GenerateRefreshTokenCommand command)
    {
        var incomingToken = command.RefreshToken?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(incomingToken))
            return await FailAsync("Refresh token is required");

        var refreshToken = await _refreshTokenCommandRepository.GetByTokenAsync(incomingToken);

        if (refreshToken is null && incomingToken.Contains(' '))
        {
            // Some clients accidentally send form-decoded tokens where '+' turns into space.
            var normalizedToken = incomingToken.Replace(' ', '+');
            refreshToken = await _refreshTokenCommandRepository.GetByTokenAsync(normalizedToken);
            if (refreshToken is not null)
                incomingToken = normalizedToken;
        }

        if (refreshToken is null)
            return await FailAsync("Refresh token was not found");

        if (refreshToken.UserId != command.UserId)
            return await FailAsync("Refresh token does not belong to this user");

        if (refreshToken.IsRevoked)
            return await FailAsync("Refresh token was already used/revoked");

        if (refreshToken.IsExpired())
            return await FailAsync("Refresh token is expired");

        if (!string.IsNullOrWhiteSpace(refreshToken.ReplacedByToken))
            return await FailAsync("Refresh token was rotated and is no longer valid");

        var tokenResponse = await _jwtTokenGeneratorService.RefreshTokenAsync(
            incomingToken,
            command.UserId,
            command.MobileNumber);

        if (tokenResponse == null)
        {
            _logger.LogWarning(
                "Refresh token generation failed for user {UserId}. Incoming token prefix: {TokenPrefix}",
                command.UserId,
                incomingToken.Length >= 6 ? incomingToken[..6] : incomingToken);

            return await FailAsync("Failed to generate new tokens");
        }

        return await OkAsync(tokenResponse);
    }
}
