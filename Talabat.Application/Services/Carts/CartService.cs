using Talabat.Application.Common.Concurrency;
using Microsoft.Extensions.Logging;

namespace Talabat.Application.Services;

public class CartService : ICartService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ProductLockService _productLockService;
    private readonly ILogger<CartService> _logger;

    public CartService(IUnitOfWork unitOfWork, ProductLockService productLockService, ILogger<CartService> logger)
    {
        _unitOfWork = unitOfWork;
        _productLockService = productLockService;
        _logger = logger;
    }

    public async Task<Result<CartResponse>> AddToCartAsync(string userId, AddToCartRequest request, CancellationToken cancellationToken)
    {
        try
        {
            using (await _productLockService.AcquireLockAsync(request.ProductId, TimeSpan.FromSeconds(5), cancellationToken))
            {
                _logger.LogInformation("Acquired lock for product {ProductId} for user {UserId}", request.ProductId, userId);

                var product = await _unitOfWork.Products.GetActiveProductByIdAsync(request.ProductId, cancellationToken);
                if (product is null)
                    return Result.Failure<CartResponse>(ProductErrors.ProductNotFound);

                if (product.Quantity < request.Quantity)
                    return Result.Failure<CartResponse>(ItemErrors.NotEnoughStock);

                var cart = await _unitOfWork.Carts.GetUserCartAsync(userId, includeItems: true, withNoTracking: false, cancellationToken);
                if (cart is null)
                {
                    cart = new Cart { UserId = userId };
                    await _unitOfWork.Carts.AddAsync(cart, cancellationToken);
                }

                var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == request.ProductId);
                if (existingItem is not null)
                {
                    if (product.Quantity < existingItem.Quantity + request.Quantity)
                        return Result.Failure<CartResponse>(ItemErrors.NotEnoughStock);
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

                product.Quantity -= request.Quantity;
                product.IsActive = product.Quantity > 0;

                await _unitOfWork.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("Successfully added product {ProductId} to cart for user {UserId}", request.ProductId, userId);

                return await GetUserCartAsync(userId, cancellationToken);
            }
        }
        catch (TimeoutException ex)
        {
            _logger.LogWarning(ex, "Timeout acquiring lock for product {ProductId}", request.ProductId);
            return Result.Failure<CartResponse>(new Error("Concurrency.Timeout", "System busy, please try again", StatusCodes.Status409Conflict));
        }
    }

    public async Task<Result> RemoveItemAsync(string userId, int itemId, CancellationToken cancellationToken)
    {
        var cart = await _unitOfWork.Carts.GetUserCartAsync(userId, includeItems: true, withNoTracking: false, cancellationToken);
        if (cart is null) return Result.Failure(CartErrors.CartNotFound);

        var item = cart.Items.FirstOrDefault(i => i.Id == itemId);
        if (item is null) return Result.Failure(ItemErrors.ItemNotFound);

        try
        {
            using (await _productLockService.AcquireLockAsync(item.ProductId, TimeSpan.FromSeconds(5), cancellationToken))
            {
                item.Product.Quantity += item.Quantity;
                if (item.Product.Quantity > 0)
                    item.Product.IsActive = true;

                _unitOfWork.CartItems.Remove(item);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            return Result.Success();
        }
        catch (TimeoutException ex)
        {
            _logger.LogWarning(ex, "Timeout acquiring lock for product {ProductId} during removal", item.ProductId);
            return Result.Failure(new Error("Concurrency.Timeout", "System busy, please try again", StatusCodes.Status409Conflict));
        }
    }

    public async Task<Result> ClearCartAsync(string userId, CancellationToken cancellationToken)
    {
        var cart = await _unitOfWork.Carts.GetUserCartAsync(userId, includeItems: true, withNoTracking: false, cancellationToken);
        if (cart is null) return Result.Failure(CartErrors.CartNotFound);

        var productIds = cart.Items.Select(i => i.ProductId).Distinct().OrderBy(id => id).ToList();
        var locks = new List<IDisposable>();

        try
        {
            foreach (var productId in productIds)
            {
                var lockObj = await _productLockService.AcquireLockAsync(productId, TimeSpan.FromSeconds(5), cancellationToken);
                locks.Add(lockObj);
            }

            foreach (var item in cart.Items)
            {
                item.Product.Quantity += item.Quantity;
                if (item.Product.Quantity > 0)
                    item.Product.IsActive = true;
            }

            _unitOfWork.CartItems.RemoveRange(cart.Items);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (TimeoutException ex)
        {
            _logger.LogWarning(ex, "Timeout acquiring locks for clearing cart for user {UserId}", userId);
            return Result.Failure(new Error("Concurrency.Timeout", "System busy, please try again", StatusCodes.Status409Conflict));
        }
        finally
        {
            foreach (var lockObj in locks.AsEnumerable().Reverse())
            {
                lockObj.Dispose();
            }
        }
    }

    // Keep existing GetUserCartAsync method unchanged
    public async Task<Result<CartResponse>> GetUserCartAsync(string userId, CancellationToken cancellationToken)
    {
        var cart = await _unitOfWork.Carts.GetUserCartAsync(userId, includeItems: true, withNoTracking: true, cancellationToken);
        if (cart is null) return Result.Failure<CartResponse>(CartErrors.CartNotFound);

        var response = new CartResponse(
            cart.Id,
            DateOnly.FromDateTime(cart.CreatedAt),
            cart.Items.Select(i => new CartItemResponse(i.Id, i.ProductId, i.Product.Name, i.Quantity, i.UnitPrice, i.Quantity * i.UnitPrice)),
            cart.Items.Sum(i => i.UnitPrice * i.Quantity)
        );
        return Result.Success(response);
    }
}