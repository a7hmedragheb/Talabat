namespace Talabat.Application.Services;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ProductLockService _productLockService;

    public OrderService(IUnitOfWork unitOfWork, ProductLockService productLockService)
    {
        _unitOfWork = unitOfWork;
        _productLockService = productLockService;
    }

    public async Task<Result<OrderResponse>> CreateOrderAsync(string userId, CancellationToken cancellationToken)
    {
        var cart = await _unitOfWork.Carts.GetUserCartAsync(userId, includeItems: true, withNoTracking: false, cancellationToken);

        if (cart is null || cart.Items.Count == 0)
            return Result.Failure<OrderResponse>(OrderErrors.EmptyCart);

        // Get all product IDs from cart and acquire locks
        var productIds = cart.Items.Select(i => i.ProductId).Distinct().OrderBy(id => id).ToList();
        var locks = new List<IDisposable>();

        try
        {
            // Acquire all locks (sorted to prevent deadlocks)
            foreach (var productId in productIds)
            {
                var lockObj = await _productLockService.AcquireLockAsync(productId, TimeSpan.FromSeconds(5), cancellationToken);
                locks.Add(lockObj);
            }

            // Re-verify stock after acquiring locks (important!)
            foreach (var item in cart.Items)
            {
                if (item.Product.Quantity < item.Quantity)
                {
                    return Result.Failure<OrderResponse>(ItemErrors.InsufficientStock);
                }
            }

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
                }).ToList()
            };

            await _unitOfWork.Orders.AddAsync(order, cancellationToken);
            _unitOfWork.CartItems.RemoveRange(cart.Items);
            
            await _unitOfWork.SaveChangesAsync(cancellationToken);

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
        finally
        {
            // Release all locks in reverse order
            foreach (var lockObj in locks.AsEnumerable().Reverse())
            {
                lockObj.Dispose();
            }
        }
    }
}