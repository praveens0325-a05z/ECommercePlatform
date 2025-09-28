using System;

namespace ECommercePlatform.Products
{
    public class Furniture : IProduct
    {
        public string Id { get; } = Guid.NewGuid().ToString();
        public string Name { get; }
        public decimal Price { get; }
        public string Category { get; } = "Furniture";

        public Furniture(string name, decimal price)
        {
            Name = name;
            Price = price;
        }
    }
}
