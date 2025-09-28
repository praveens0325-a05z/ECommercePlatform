using ECommercePlatform.Products;

namespace ECommercePlatform.Decorators
{
    public abstract class ProductDecorator : IProduct
    {
        protected readonly IProduct _product;

        public ProductDecorator(IProduct product)
        {
            _product = product;
        }

        public string Id => _product.Id;
        public string Name => _product.Name;
        public decimal Price => _product.Price;
        public string Category => _product.Category;  // Forward Category
    }
}
