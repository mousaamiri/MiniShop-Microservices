using Identity.Api.Data;
using Identity.Api.Dtos;
using Identity.Api.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Identity.Api.Features.GetUser;

public record GetUserQuery(Guid UserId) : IRequest<UserDto>;

public class GetUserQueryHandler : IRequestHandler<GetUserQuery, UserDto>
{
    private readonly IdentityDbContext _dbContext;

    public GetUserQueryHandler(IdentityDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<UserDto> Handle(GetUserQuery request, CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users.SingleOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);
        if (user is null)
        {
            throw new AppException(404, "User not found", "No user exists with the given id.");
        }

        return UserMapper.ToDto(user);
    }
}
