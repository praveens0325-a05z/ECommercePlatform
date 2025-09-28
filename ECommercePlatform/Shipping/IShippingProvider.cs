namespace ECommercePlatform.Shipping
{
    public interface IShippingProvider
    {
        void ShipOrder(string orderId, string address);
    }
}
