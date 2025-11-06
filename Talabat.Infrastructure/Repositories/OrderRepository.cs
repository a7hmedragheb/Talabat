using Talabat.Application.Common.Interfaces.Repositories;

namespace Talabat.Infrastructure.Repositories;
public class OrderRepository : GenericRepository<Order>, IOrderRepository
{
	private new readonly ApplicationDbContext _context;
	public OrderRepository(ApplicationDbContext context) : base(context)
	{
		_context = context;
	}

	public async Task<IEnumerable<Order>> GetUserOrdersAsync(string userId, CancellationToken cancellationToken = default)
	{
		return await _context.Orders
			.Include(o => o.Items)
			.ThenInclude(i => i.Product)
			.Where(o => o.UserId == userId)
			.AsNoTracking()
			.ToListAsync(cancellationToken);
	}

	public async Task<Order?> GetOrderWithItemsAsync(int orderId, CancellationToken cancellationToken = default)
	{
		return await _context.Orders
			.Include(o => o.Items)
			.SingleOrDefaultAsync(o => o.Id == orderId, cancellationToken);
	}
}
