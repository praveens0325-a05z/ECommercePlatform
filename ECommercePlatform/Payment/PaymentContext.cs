using ECommercePlatform.Orders;

namespace ECommercePlatform.Payment
{
    public class PaymentContext
{
    private readonly IPaymentStrategy _strategy;

    public PaymentContext(IPaymentStrategy strategy)
    {
        _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
    }

    public Task<bool> PayAsync(Order order, CancellationToken token)
    {
        //if (order == null) throw new ArgumentNullException(nameof(order));
        return _strategy.PayAsync(order.Total, token); // async call
    }
}
}
