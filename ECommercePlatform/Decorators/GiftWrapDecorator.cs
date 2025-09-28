using ECommercePlatform.Products;

namespace ECommercePlatform.Decorators
{
    public class GiftWrapDecorator : ProductDecorator
    {
        public GiftWrapDecorator(IProduct product) : base(product) { }

        public new decimal Price => _product.Price + 50; // Extra cost for gift wrap
        public new string Name => _product.Name + " (Gift Wrapped)";
    }
}
