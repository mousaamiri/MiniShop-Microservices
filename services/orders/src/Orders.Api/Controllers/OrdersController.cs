using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Orders.Api.Dtos;
using Orders.Api.Features.CancelOrder;
using Orders.Api.Features.GetAllOrders;
using Orders.Api.Features.GetMyOrders;
using Orders.Api.Features.GetOrderById;
using Orders.Api.Features.PlaceOrder;
using Orders.Api.Features.UpdateOrderStatus;
using Orders.Api.Services;

namespace Orders.Api.Controllers;

[ApiController]
[Route("api/v1/orders")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ActionResult<OrderDto>> PlaceOrder(CreateOrderRequest request, CancellationToken cancellationToken)
    {
        var lines = request.Items.Select(item => new OrderLine(item.ProductId, item.Quantity)).ToList();
        var order = await _mediator.Send(new PlaceOrderCommand(User.GetUserId(), lines), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    [HttpGet("mine")]
    public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetMine(CancellationToken cancellationToken)
    {
        var orders = await _mediator.Send(new GetMyOrdersQuery(User.GetUserId()), cancellationToken);
        return Ok(orders);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OrderDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var order = await _mediator.Send(new GetOrderByIdQuery(id, User.GetUserId(), User.IsAdmin()), cancellationToken);
        return Ok(order);
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<ActionResult<OrderDto>> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var order = await _mediator.Send(new CancelOrderCommand(id, User.GetUserId(), User.IsAdmin()), cancellationToken);
        return Ok(order);
    }

    [HttpGet]
    [Authorize(Policy = "Admin")]
    public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetAll(CancellationToken cancellationToken)
    {
        var orders = await _mediator.Send(new GetAllOrdersQuery(), cancellationToken);
        return Ok(orders);
    }

    [HttpPut("{id:guid}/status")]
    [Authorize(Policy = "Admin")]
    public async Task<ActionResult<OrderDto>> UpdateStatus(Guid id, UpdateOrderStatusRequest request, CancellationToken cancellationToken)
    {
        var order = await _mediator.Send(new UpdateOrderStatusCommand(id, request.Status), cancellationToken);
        return Ok(order);
    }
}
