using System.ComponentModel.DataAnnotations;

namespace Identity.Api.Dtos;

public class LogoutRequest
{
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}
