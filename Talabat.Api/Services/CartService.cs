namespace Talabat.Api.Services;

// TODO : Check the logic after Testing
// TODO : Stock quantity check
public class CartService : ICartService  
{
	private readonly ApplicationDbContext _context;
	public CartService(ApplicationDbContext context)
	{
		_context = context;
	}

	public async Task<Result<CartResponse>> GetUserCartAsync(string userId, CancellationToken cancellationToken)
	{
		var cart = await _context.Carts
			.Include(c => c.Items)
			.ThenInclude(i => i.Product)
			.AsNoTracking()
			.SingleOrDefaultAsync(c => c.UserId == userId, cancellationToken);

		if (cart is null)
			return Result.Failure<CartResponse>(CartErrors.CartNotFound);

		var response = new CartResponse(
			cart.Id,
			DateOnly.FromDateTime(cart.CreatedAt),
			cart.Items.Select(i => new CartItemResponse(
				i.Id,
				i.ProductId,
				i.Product.Name,
				i.Quantity,
				i.UnitPrice,
				i.Quantity * i.UnitPrice
			)),
			cart.Items.Sum(i => i.UnitPrice * i.Quantity)
		);

		return Result.Success(response);
	}

	public async Task<Result<CartResponse>> AddToCartAsync(string userId, AddToCartRequest request, CancellationToken cancellationToken)
	{
		var product = await _context.Products
			.FirstOrDefaultAsync(p => p.Id == request.ProductId, cancellationToken);

		if (product is null)
			return Result.Failure<CartResponse>(ProductErrors.ProductNotFound);

		var cart = await _context.Carts
			.Include(c => c.Items)
			.FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);

		if (cart is null)
		{
			cart = new Cart { UserId = userId };
			_context.Carts.Add(cart);
		}

		var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == request.ProductId);
		if (existingItem is not null)
		{
			existingItem.Quantity += request.Quantity;
		}
		else
		{
			cart.Items.Add(new CartItem
			{
				ProductId = product.Id,
				Quantity = request.Quantity,
				UnitPrice = product.Price
			});
		}

		await _context.SaveChangesAsync(cancellationToken);

		return await GetUserCartAsync(userId, cancellationToken);
	}

	public async Task<Result> RemoveItemAsync(string userId, int itemId, CancellationToken cancellationToken)
	{
		var cart = await _context.Carts
			.Include(c => c.Items)
			.FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);

		if (cart is null)
			return Result.Failure(CartErrors.CartNotFound);

		var item = cart.Items.FirstOrDefault(i => i.Id == itemId);
		if (item is null)
			return Result.Failure(ItemErrors.ItemNotFound);

		_context.CartItems.Remove(item);
		await _context.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}

	public async Task<Result> ClearCartAsync(string userId, CancellationToken cancellationToken)
	{
		var cart = await _context.Carts
			.Include(c => c.Items)
			.FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);

		if (cart is null)
			return Result.Failure(CartErrors.CartNotFound);

		_context.CartItems.RemoveRange(cart.Items);
		await _context.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}
}
