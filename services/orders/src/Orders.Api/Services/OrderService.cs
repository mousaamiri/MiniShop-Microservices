using Microsoft.EntityFrameworkCore;
using Orders.Api.Abstractions;
using Orders.Api.Data;
using Orders.Api.Entities;
using MiniShop.Contracts.Orders;

namespace Orders.Api.Services;

public sealed record OrderLine(Guid ProductId, int Quantity);

public class OrderService
{
    private readonly OrdersDbContext _db;
    private readonly IProductCatalogClient _catalog;
    private readonly IEventPublisher _publisher;
    private readonly TimeProvider _timeProvider;

    public OrderService(
        OrdersDbContext db,
        IProductCatalogClient catalog,
        IEventPublisher publisher,
        TimeProvider timeProvider)
    {
        _db = db;
        _catalog = catalog;
        _publisher = publisher;
        _timeProvider = timeProvider;
    }

    public async Task<Order> PlaceOrderAsync(Guid userId, IReadOnlyList<OrderLine> lines, CancellationToken cancellationToken)
    {
        if (lines.Count == 0)
        {
            throw new InvalidOrderStateException("An order must contain at least one item.");
        }

        var order = new Order
        {
            Id = Guid.CreateVersion7(),
            UserId = userId,
            Status = OrderStatus.Pending,
            CreatedAtUtc = _timeProvider.GetUtcNow().UtcDateTime
        };

        foreach (var line in lines)
        {
            if (line.Quantity < 1)
            {
                throw new InvalidOrderStateException("Quantity must be at least 1.");
            }

            var product = await _catalog.GetProductAsync(line.ProductId, cancellationToken);
            if (product is null || !product.IsAvailable)
            {
                throw new ProductUnavailableException(line.ProductId);
            }

            order.Items.Add(new OrderItem
            {
                Id = Guid.CreateVersion7(),
                OrderId = order.Id,
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = product.Price,
                Quantity = line.Quantity
            });
        }

        order.TotalAmount = order.Items.Sum(item => item.UnitPrice * item.Quantity);

        _db.Orders.Add(order);
        await _db.SaveChangesAsync(cancellationToken);

        var orderPlaced = OrderPlaced.Create(order.Id, order.UserId, order.TotalAmount, order.Items.Count, _timeProvider);
        await _publisher.PublishAsync(orderPlaced, cancellationToken);

        return order;
    }

    public Task<Order?> GetByIdAsync(Guid orderId, CancellationToken cancellationToken) =>
        _db.Orders
            .Include(order => order.Items)
            .FirstOrDefaultAsync(order => order.Id == orderId, cancellationToken);

    public Task<List<Order>> GetForUserAsync(Guid userId, CancellationToken cancellationToken) =>
        _db.Orders
            .Include(order => order.Items)
            .Where(order => order.UserId == userId)
            .OrderByDescending(order => order.CreatedAtUtc)
            .ToListAsync(cancellationToken);

    public Task<List<Order>> GetAllAsync(CancellationToken cancellationToken) =>
        _db.Orders
            .Include(order => order.Items)
            .OrderByDescending(order => order.CreatedAtUtc)
            .ToListAsync(cancellationToken);

    public async Task<Order> CancelAsync(Order order, CancellationToken cancellationToken)
    {
        if (order.Status != OrderStatus.Pending)
        {
            throw new InvalidOrderStateException($"Cannot cancel an order in '{order.Status}' state.");
        }

        order.Status = OrderStatus.Cancelled;
        await _db.SaveChangesAsync(cancellationToken);
        return order;
    }

    public async Task<Order> MarkAsPaidAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var order = await GetByIdAsync(orderId, cancellationToken)
            ?? throw new NotFoundException($"Order '{orderId}' was not found.");

        return await ApplyPaidAsync(order, cancellationToken);
    }

    public async Task<Order> MarkAsPaidAsync(Order order, CancellationToken cancellationToken) =>
        await ApplyPaidAsync(order, cancellationToken);

    public async Task<Order> ChangeStatusAsync(Order order, OrderStatus targetStatus, CancellationToken cancellationToken)
    {
        if (order.Status == targetStatus)
        {
            return order;
        }

        switch (targetStatus)
        {
            case OrderStatus.Paid:
                return await ApplyPaidAsync(order, cancellationToken);
            case OrderStatus.Cancelled:
                return await CancelAsync(order, cancellationToken);
            default:
                throw new InvalidOrderStateException($"Transition to '{targetStatus}' is not allowed.");
        }
    }

    private async Task<Order> ApplyPaidAsync(Order order, CancellationToken cancellationToken)
    {
        if (order.Status == OrderStatus.Paid)
        {
            return order;
        }

        if (order.Status != OrderStatus.Pending)
        {
            throw new InvalidOrderStateException($"Cannot mark an order in '{order.Status}' state as paid.");
        }

        order.Status = OrderStatus.Paid;
        await _db.SaveChangesAsync(cancellationToken);
        return order;
    }
}
