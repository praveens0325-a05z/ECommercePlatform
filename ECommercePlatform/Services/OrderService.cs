using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ECommercePlatform.Creational.Singleton;
using ECommercePlatform.Orders;
using ECommercePlatform.Payment;
using ECommercePlatform.Products;
using ECommercePlatform.Shipping;

namespace ECommercePlatform.Services
{
    public class OrderService
    {
        private readonly IShippingProvider _shipping;

        public OrderService(IShippingProvider shipping) => _shipping = shipping;

        public Order CreateOrder(string userId)
        {
            var items = CartManager.Instance.GetCart(userId);
            return new Order(userId, items);
        }

        public async Task<bool> CheckoutAsync(Order order, IPaymentStrategy payment, CancellationToken ct)
        {
            if (!order.Items.Any()) return false;

            var total = order.Items.Sum(i => i.Price);
            bool paid = await payment.PayAsync(total, ct);
            if (!paid) return false;

            _shipping.ShipOrder(order.Id, "Some Address");
            CartManager.Instance.ClearCart(order.UserId);
            return true;
        }
    }
}
