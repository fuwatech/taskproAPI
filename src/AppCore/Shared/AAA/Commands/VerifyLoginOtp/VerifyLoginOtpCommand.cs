namespace Suspect.TaskPro.AppCore.Shared.AAA.Commands.VerifyLoginOtp;

using OysterFx.AppCore.Shared.Commands;

public class VerifyLoginOtpCommand : ICommand<VerifyLoginOtpCommandResult?>
{
    public string? MobileNumber { get; set; }
    public string? Code { get; set; }
    public string? ReferrerMobileNumber { get; set; }

    public VerifyLoginOtpCommand(string? mobileNumber, string? code, string? referrerMobileNumber = null)
    {
        MobileNumber = mobileNumber;
        Code = code;
        ReferrerMobileNumber = referrerMobileNumber;
    }

    public static VerifyLoginOtpCommand CreateInstance(string? mobileNumber, string? code, string? referrerMobileNumber = null)
        => new(mobileNumber, code, referrerMobileNumber);
}
