using Identity.Api.Data;
using Identity.Api.Dtos;
using Identity.Api.Infrastructure;
using Identity.Api.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Identity.Api.Features.Refresh;

public record RefreshCommand(string RefreshToken) : IRequest<AuthResponse>;

public class RefreshCommandHandler : IRequestHandler<RefreshCommand, AuthResponse>
{
    private readonly IdentityDbContext _dbContext;
    private readonly TokenService _tokenService;
    private readonly TimeProvider _timeProvider;

    public RefreshCommandHandler(
        IdentityDbContext dbContext,
        TokenService tokenService,
        TimeProvider timeProvider)
    {
        _dbContext = dbContext;
        _tokenService = tokenService;
        _timeProvider = timeProvider;
    }

    public async Task<AuthResponse> Handle(RefreshCommand request, CancellationToken cancellationToken)
    {
        var now = _timeProvider.GetUtcNow().UtcDateTime;
        var tokenHash = TokenService.HashRefreshToken(request.RefreshToken);

        var storedToken = await _dbContext.RefreshTokens
            .SingleOrDefaultAsync(token => token.TokenHash == tokenHash, cancellationToken);

        if (storedToken is null || storedToken.RevokedAtUtc is not null || storedToken.ExpiresAtUtc <= now)
        {
            throw new AppException(401, "Invalid refresh token", "The refresh token is invalid or has expired.");
        }

        var user = await _dbContext.Users.SingleOrDefaultAsync(u => u.Id == storedToken.UserId, cancellationToken);
        if (user is null || !user.IsActive)
        {
            throw new AppException(401, "Invalid refresh token", "The refresh token is no longer valid.");
        }

        storedToken.RevokedAtUtc = now;

        var (rawRefreshToken, newRefreshToken) = _tokenService.CreateRefreshToken(user.Id);
        var (accessToken, accessTokenExpiresAtUtc) = _tokenService.CreateAccessToken(user);

        _dbContext.RefreshTokens.Add(newRefreshToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new AuthResponse(accessToken, rawRefreshToken, accessTokenExpiresAtUtc, newRefreshToken.ExpiresAtUtc);
    }
}
