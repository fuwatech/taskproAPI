namespace Suspect.TaskPro.Endpoints.Api.Auth;

public class VerifyOtpLoginRequest
{
    public string? Code { get; set; }
    public string? ReferrerMobileNumber { get; set; }
}
