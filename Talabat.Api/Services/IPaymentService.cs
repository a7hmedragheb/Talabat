namespace Talabat.Api.Services;
public interface IPaymentService
{
	Task<Result<PayOrderResponse>> PayOrderAsync(int orderId, PayOrderRequest request, CancellationToken cancellationToken);
}