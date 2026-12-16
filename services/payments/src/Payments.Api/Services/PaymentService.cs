using Microsoft.EntityFrameworkCore;
using Payments.Api.Abstractions;
using Payments.Api.Data;
using Payments.Api.Entities;
using MiniShop.Contracts.Payments;

namespace Payments.Api.Services;

public sealed class PaymentService
{
    private readonly PaymentsDbContext _dbContext;
    private readonly IPaymentGateway _paymentGateway;
    private readonly IEventPublisher _eventPublisher;
    private readonly TimeProvider _timeProvider;

    public PaymentService(
        PaymentsDbContext dbContext,
        IPaymentGateway paymentGateway,
        IEventPublisher eventPublisher,
        TimeProvider timeProvider)
    {
        _dbContext = dbContext;
        _paymentGateway = paymentGateway;
        _eventPublisher = eventPublisher;
        _timeProvider = timeProvider;
    }

    public async Task<Payment> CreateAsync(Guid userId, Guid orderId, decimal amount, CancellationToken cancellationToken)
    {
        var now = _timeProvider.GetUtcNow().UtcDateTime;

        var payment = new Payment
        {
            Id = Guid.CreateVersion7(),
            OrderId = orderId,
            UserId = userId,
            Amount = amount,
            Status = PaymentStatus.Pending,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        _dbContext.Payments.Add(payment);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return payment;
    }

    public async Task<Payment> ConfirmAsync(
        Guid paymentId,
        Guid userId,
        bool isAdmin,
        bool simulateFailure,
        CancellationToken cancellationToken)
    {
        var payment = await _dbContext.Payments
            .FirstOrDefaultAsync(x => x.Id == paymentId, cancellationToken)
            ?? throw new NotFoundException($"Payment '{paymentId}' was not found.");

        EnsureOwnerOrAdmin(payment, userId, isAdmin);

        if (payment.Status != PaymentStatus.Pending)
        {
            return payment;
        }

        var gatewayResult = await _paymentGateway.ChargeAsync(payment.Id, payment.Amount, simulateFailure, cancellationToken);

        var now = _timeProvider.GetUtcNow().UtcDateTime;
        payment.Status = gatewayResult.Success ? PaymentStatus.Succeeded : PaymentStatus.Failed;
        payment.UpdatedAtUtc = now;

        await _dbContext.SaveChangesAsync(cancellationToken);

        if (gatewayResult.Success)
        {
            await _eventPublisher.PublishAsync(
                new PaymentSucceeded(
                    Guid.CreateVersion7(),
                    now,
                    payment.Id,
                    payment.OrderId,
                    payment.UserId,
                    payment.Amount),
                cancellationToken);
        }
        else
        {
            await _eventPublisher.PublishAsync(
                new PaymentFailed(
                    Guid.CreateVersion7(),
                    now,
                    payment.Id,
                    payment.OrderId,
                    payment.UserId,
                    payment.Amount,
                    gatewayResult.FailureReason ?? "Payment failed."),
                cancellationToken);
        }

        return payment;
    }

    public async Task<Payment> GetByIdAsync(Guid paymentId, Guid userId, bool isAdmin, CancellationToken cancellationToken)
    {
        var payment = await _dbContext.Payments
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == paymentId, cancellationToken)
            ?? throw new NotFoundException($"Payment '{paymentId}' was not found.");

        EnsureOwnerOrAdmin(payment, userId, isAdmin);

        return payment;
    }

    public Task<List<Payment>> GetMineAsync(Guid userId, CancellationToken cancellationToken) =>
        _dbContext.Payments
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);

    public Task<List<Payment>> GetAllAsync(CancellationToken cancellationToken) =>
        _dbContext.Payments
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);

    private static void EnsureOwnerOrAdmin(Payment payment, Guid userId, bool isAdmin)
    {
        if (!isAdmin && payment.UserId != userId)
        {
            throw new ForbiddenException("The current user is not allowed to access this payment.");
        }
    }
}
