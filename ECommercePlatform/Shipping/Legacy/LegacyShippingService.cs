using System;

namespace ECommercePlatform.Shipping.Legacy
{
    public class LegacyShippingService
    {
        public void Ship(string orderId, string address)
        {
            Console.WriteLine($"Shipping {orderId} to {address} via Legacy System");
        }
    }
}
