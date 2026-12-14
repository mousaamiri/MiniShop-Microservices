using Identity.Api.Data;
using Identity.Api.Dtos;
using Identity.Api.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Identity.Api.Features.GetCurrentUser;

public record GetCurrentUserQuery(Guid UserId) : IRequest<UserDto>;

public class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, UserDto>
{
    private readonly IdentityDbContext _dbContext;

    public GetCurrentUserQueryHandler(IdentityDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<UserDto> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users.SingleOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);
        if (user is null)
        {
            throw new AppException(404, "User not found", "The current user no longer exists.");
        }

        return UserMapper.ToDto(user);
    }
}
