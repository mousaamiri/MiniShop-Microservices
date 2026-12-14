using Identity.Api.Data;
using Identity.Api.Dtos;
using Identity.Api.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Identity.Api.Features.UpdateUserActive;

public record UpdateUserActiveCommand(Guid UserId, bool IsActive) : IRequest<UserDto>;

public class UpdateUserActiveCommandHandler : IRequestHandler<UpdateUserActiveCommand, UserDto>
{
    private readonly IdentityDbContext _dbContext;

    public UpdateUserActiveCommandHandler(IdentityDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<UserDto> Handle(UpdateUserActiveCommand request, CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users.SingleOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);
        if (user is null)
        {
            throw new AppException(404, "User not found", "No user exists with the given id.");
        }

        user.IsActive = request.IsActive;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return UserMapper.ToDto(user);
    }
}
