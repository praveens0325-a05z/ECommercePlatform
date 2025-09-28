using System;

namespace ECommercePlatform.Products
{
    public interface IProduct
    {
        string Id { get; }
        string Name { get; }
        decimal Price { get; }
        string Category { get; } // NEW property
    }
}
