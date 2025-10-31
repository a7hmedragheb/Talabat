using Microsoft.AspNetCore.RateLimiting;

namespace Talabat.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
[EnableRateLimiting(RateLimiters.Concurrency)]
public class OrdersController : ControllerBase
{
	private readonly IOrderService _orderService;
	public OrdersController(IOrderService orderService)
	{
		_orderService = orderService;
	}

	[HttpGet("")]
	public async Task<IActionResult> GetOrders(CancellationToken cancellationToken)
	{
		var userId = User.GetUserId();

		var result = await _orderService.GetUserOrdersAsync(userId!, cancellationToken);

		return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
	}

	[HttpPost("")]
	public async Task<IActionResult> CreateOrder(CancellationToken cancellationToken)
	{
		var userId = User.GetUserId();

		var result = await _orderService.CreateOrderAsync(userId!, cancellationToken);

		return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
	}

	[HttpPut("{orderId}/status")]
	public async Task<IActionResult> UpdateOrderStatus([FromRoute] int orderId, [FromBody] UpdateOrderStatusRequest request, CancellationToken cancellationToken)
	{
		var result = await _orderService.UpdateOrderStatusAsync(orderId, request.Status, cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}
}
