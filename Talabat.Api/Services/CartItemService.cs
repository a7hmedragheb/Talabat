namespace Talabat.Api.Services;

public class CartItemService : ICartItemService
{
	private readonly ApplicationDbContext _context;
	public CartItemService(ApplicationDbContext context)
	{
		_context = context;
	}

	public async Task<Result<IEnumerable<CartItemResponse>>> GetAllItemsAsync(string userId, CancellationToken cancellationToken)
	{
		var cart = await _context.Carts
			.Include(c => c.Items)
			.ThenInclude(i => i.Product)
			.AsNoTracking()
			.FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);

		if (cart is null)
			return Result.Failure<IEnumerable<CartItemResponse>>(CartErrors.CartNotFound);

		var items = cart.Items.Select(i => new CartItemResponse(
			i.Id,
			i.ProductId,
			i.Product.Name,
			i.Quantity,
			i.UnitPrice,
			i.Quantity * i.UnitPrice
		));

		return Result.Success(items);
	}

	public async Task<Result<CartItemResponse>> GetItemByIdAsync(string userId, int itemId, CancellationToken cancellationToken)
	{
		var item = await _context.CartItems
			.Include(i => i.Product)
			.Include(i => i.Cart)
			.FirstOrDefaultAsync(i => i.Id == itemId && i.Cart.UserId == userId, cancellationToken);

		if (item is null)
			return Result.Failure<CartItemResponse>(ItemErrors.ItemNotFound);

		var response = new CartItemResponse(
			item.Id,
			item.ProductId,
			item.Product.Name,
			item.Quantity,
			item.UnitPrice,
			item.Quantity * item.UnitPrice
		);

		return Result.Success(response);
	}

	public async Task<Result> UpdateQuantityAsync(string userId, int itemId, int quantity, CancellationToken cancellationToken)
	{
		var item = await _context.CartItems
			.Include(i => i.Cart)
			.FirstOrDefaultAsync(i => i.Id == itemId && i.Cart.UserId == userId, cancellationToken);

		if (item is null)
			return Result.Failure(ItemErrors.ItemNotFound);

		if (quantity <= 0)
			return Result.Failure(ItemErrors.InvalidQuantity);

		item.Quantity = quantity;
		await _context.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}
}
