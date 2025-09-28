using System;

namespace ECommercePlatform.Products
{
    public class Grocery : IProduct
    {
        public string Id { get; } = Guid.NewGuid().ToString();
        public string Name { get; }
        public decimal Price { get; }
        public string Category { get; } = "Grocery";

        public Grocery(string name, decimal price)
        {
            Name = name;
            Price = price;
        }
    }
}
