namespace Supect.TaskPro.Endpoints.Auth.Api.Data;

using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

public class AppUser : IdentityUser
{
    public string MobileNumber { get; set; } = default!;

    [MaxLength(100)]
    public string? DisplayName { get; set; }

    [MaxLength(1000)]
    public string? ProfileImageUrl { get; set; }
}
