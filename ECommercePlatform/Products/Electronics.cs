using System;

namespace ECommercePlatform.Products
{
    public class Electronics : IProduct
    {
        public string Id { get; } = Guid.NewGuid().ToString(); // string
        public string Name { get; }
        public decimal Price { get; }
        public string Category { get; } = "Electronics";

        public Electronics(string name, decimal price)
        {
            Name = name;
            Price = price;
        }
    }
}
