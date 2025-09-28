using System;

namespace ECommercePlatform.Products
{
    public class Clothing : IProduct
    {
        public string Id { get; } = Guid.NewGuid().ToString();
        public string Name { get; }
        public decimal Price { get; }
        public string Category { get; } = "Clothing";

        public Clothing(string name, decimal price)
        {
            Name = name;
            Price = price;
        }
    }
}
