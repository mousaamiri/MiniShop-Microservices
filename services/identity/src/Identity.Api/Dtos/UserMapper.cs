using Identity.Api.Entities;

namespace Identity.Api.Dtos;

public static class UserMapper
{
    public static UserDto ToDto(User user) => new(
        user.Id,
        user.Email,
        user.FullName,
        user.Role.ToString(),
        user.IsActive,
        user.CreatedAtUtc);
}
