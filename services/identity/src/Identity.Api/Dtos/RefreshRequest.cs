using System.ComponentModel.DataAnnotations;

namespace Identity.Api.Dtos;

public class RefreshRequest
{
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}
