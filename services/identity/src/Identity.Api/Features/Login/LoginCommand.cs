using Identity.Api.Data;
using Identity.Api.Dtos;
using Identity.Api.Entities;
using Identity.Api.Infrastructure;
using Identity.Api.Services;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Identity.Api.Features.Login;

public record LoginCommand(string Email, string Password) : IRequest<AuthResponse>;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponse>
{
    private readonly IdentityDbContext _dbContext;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly TokenService _tokenService;

    public LoginCommandHandler(
        IdentityDbContext dbContext,
        IPasswordHasher<User> passwordHasher,
        TokenService tokenService)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<AuthResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await _dbContext.Users.SingleOrDefaultAsync(u => u.Email == email, cancellationToken);
        if (user is null)
        {
            throw new AppException(401, "Invalid credentials", "The email or password is incorrect.");
        }

        var verification = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verification == PasswordVerificationResult.Failed)
        {
            throw new AppException(401, "Invalid credentials", "The email or password is incorrect.");
        }

        if (!user.IsActive)
        {
            throw new AppException(403, "Account is inactive", "This account has been deactivated.");
        }

        var (rawRefreshToken, refreshToken) = _tokenService.CreateRefreshToken(user.Id);
        var (accessToken, accessTokenExpiresAtUtc) = _tokenService.CreateAccessToken(user);

        _dbContext.RefreshTokens.Add(refreshToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new AuthResponse(accessToken, rawRefreshToken, accessTokenExpiresAtUtc, refreshToken.ExpiresAtUtc);
    }
}
