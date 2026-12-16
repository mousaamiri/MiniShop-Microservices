using Identity.Api.Abstractions;
using Identity.Api.Data;
using Identity.Api.Dtos;
using Identity.Api.Entities;
using MiniShop.Contracts.Identity;
using Identity.Api.Infrastructure;
using Identity.Api.Services;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Identity.Api.Features.Register;

public record RegisterCommand(string Email, string Password, string FullName) : IRequest<AuthResponse>;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponse>
{
    private readonly IdentityDbContext _dbContext;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly TokenService _tokenService;
    private readonly IEventPublisher _eventPublisher;
    private readonly TimeProvider _timeProvider;

    public RegisterCommandHandler(
        IdentityDbContext dbContext,
        IPasswordHasher<User> passwordHasher,
        TokenService tokenService,
        IEventPublisher eventPublisher,
        TimeProvider timeProvider)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _eventPublisher = eventPublisher;
        _timeProvider = timeProvider;
    }

    public async Task<AuthResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var emailExists = await _dbContext.Users.AnyAsync(user => user.Email == email, cancellationToken);
        if (emailExists)
        {
            throw new AppException(409, "Email already registered", "A user with this email already exists.");
        }

        var user = new User
        {
            Id = Guid.CreateVersion7(),
            Email = email,
            FullName = request.FullName.Trim(),
            Role = UserRole.Customer,
            IsActive = true,
            CreatedAtUtc = _timeProvider.GetUtcNow().UtcDateTime,
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        var (rawRefreshToken, refreshToken) = _tokenService.CreateRefreshToken(user.Id);
        var (accessToken, accessTokenExpiresAtUtc) = _tokenService.CreateAccessToken(user);

        _dbContext.Users.Add(user);
        _dbContext.RefreshTokens.Add(refreshToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _eventPublisher.PublishAsync(
            new UserRegistered(
                Guid.NewGuid(),
                user.CreatedAtUtc,
                user.Id,
                user.Email,
                user.FullName,
                user.Role.ToString()),
            cancellationToken);

        return new AuthResponse(accessToken, rawRefreshToken, accessTokenExpiresAtUtc, refreshToken.ExpiresAtUtc);
    }
}
