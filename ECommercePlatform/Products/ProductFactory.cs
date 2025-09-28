using System;

namespace ECommercePlatform.Products
{
    public static class ProductFactory
    {
        public static IProduct CreateProduct(string category, string name, decimal price)
        {
           return category.ToLower() switch
            {
                "electronics" => new Electronics(name, price),
                "clothing"    => new Clothing(name, price),
                "grocery"     => new Grocery(name, price),
                "furniture"   => new Furniture(name, price),
                _             => throw new ArgumentException($"Unknown product category: {category}")
            };
        }
    }
}
