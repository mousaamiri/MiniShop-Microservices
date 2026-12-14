using Identity.Api.Data;
using Identity.Api.Dtos;
using Identity.Api.Entities;
using Identity.Api.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Identity.Api.Features.UpdateUserRole;

public record UpdateUserRoleCommand(Guid UserId, UserRole Role) : IRequest<UserDto>;

public class UpdateUserRoleCommandHandler : IRequestHandler<UpdateUserRoleCommand, UserDto>
{
    private readonly IdentityDbContext _dbContext;

    public UpdateUserRoleCommandHandler(IdentityDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<UserDto> Handle(UpdateUserRoleCommand request, CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users.SingleOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);
        if (user is null)
        {
            throw new AppException(404, "User not found", "No user exists with the given id.");
        }

        user.Role = request.Role;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return UserMapper.ToDto(user);
    }
}
