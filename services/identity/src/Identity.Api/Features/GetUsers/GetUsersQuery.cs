using Identity.Api.Data;
using Identity.Api.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Identity.Api.Features.GetUsers;

public record GetUsersQuery : IRequest<IReadOnlyList<UserDto>>;

public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, IReadOnlyList<UserDto>>
{
    private readonly IdentityDbContext _dbContext;

    public GetUsersQueryHandler(IdentityDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<UserDto>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await _dbContext.Users
            .OrderBy(user => user.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return users.Select(UserMapper.ToDto).ToList();
    }
}
