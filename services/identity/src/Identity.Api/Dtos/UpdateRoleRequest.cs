using System.ComponentModel.DataAnnotations;
using Identity.Api.Entities;

namespace Identity.Api.Dtos;

public class UpdateRoleRequest
{
    [Required]
    public UserRole Role { get; set; }
}
