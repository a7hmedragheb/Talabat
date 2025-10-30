namespace Talabat.Api.Services;

public class OrderService : IOrderService
{
	private readonly ApplicationDbContext _context;
	public OrderService(ApplicationDbContext context)
	{
		_context = context;
	}

	public async Task<Result<IEnumerable<OrderResponse>>> GetUserOrdersAsync(string userId, CancellationToken cancellationToken)
	{
		var orders = await _context.Orders
			  .Include(o => o.Items)
			  .ThenInclude(i => i.Product)
			  .Where(o => o.UserId == userId)
			  .AsNoTracking()
			  .ToListAsync(cancellationToken);

		var response = orders.Select(o => new OrderResponse(
			   o.Id,
			   DateOnly.FromDateTime(o.CreatedAt),
			   o.Status.ToString(),
			   o.TotalPrice,
			   o.Items.Select(i => new OrderItemResponse(
				   i.ProductId,
				   i.Product.Name,
				   i.Quantity,
				   i.UnitPrice,
				   i.Quantity * i.UnitPrice
			   ))
		   ));

		return Result.Success(response);
	}

	public async Task<Result<OrderResponse>> CreateOrderAsync(string userId, CancellationToken cancellationToken)
	{
		var cart = await _context.Carts
		.Include(c => c.Items)
		.ThenInclude(i => i.Product)
		.FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);

		if (cart is null || cart.Items.Count == 0)
			return Result.Failure<OrderResponse>(OrderErrors.EmptyCart);

		var order = new Order
		{
			UserId = userId,
			CreatedAt = DateTime.UtcNow,
			Status = OrderStatus.Pending,
			TotalPrice = cart.Items.Sum(i => i.Quantity * i.UnitPrice),
			Items = cart.Items.Select(i => new OrderItem
			{
				ProductId = i.ProductId,
				Quantity = i.Quantity,
				UnitPrice = i.UnitPrice
			})
			.ToList()
		};

		_context.Orders.Add(order);

		_context.CartItems.RemoveRange(cart.Items);

		await _context.SaveChangesAsync(cancellationToken);

		var response = new OrderResponse(
			order.Id,
			DateOnly.FromDateTime(order.CreatedAt),
			order.Status.ToString(),
			order.TotalPrice,
			order.Items.Select(i => new OrderItemResponse(
				i.ProductId,
				i.Product.Name,
				i.Quantity,
				i.UnitPrice,
				i.Quantity * i.UnitPrice
			))
		);

		return Result.Success(response);
	}

	public async Task<Result> UpdateOrderStatusAsync(int orderId, OrderStatus newStatus, CancellationToken cancellationToken)
	{
		var order = await _context.Orders.FindAsync(orderId);

		if (order is null)
			return Result.Failure(OrderErrors.OrderNotFound);

		order.Status = newStatus;

		await _context.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}
}