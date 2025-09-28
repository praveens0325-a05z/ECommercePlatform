using System;

namespace ECommercePlatform.Shipping
{
    public class ShippingAdapter : IShippingProvider
    {
        private readonly Legacy.LegacyShippingService _legacy;

        public ShippingAdapter()
        {
            _legacy = new Legacy.LegacyShippingService();
        }

        public void ShipOrder(string orderId, string address)
        {
            // Adapter translates the call to legacy system
            _legacy.Ship(orderId, address);
            Console.WriteLine($"🚚 [Adapter] Order {orderId} shipped to {address}");
        }
    }
}
