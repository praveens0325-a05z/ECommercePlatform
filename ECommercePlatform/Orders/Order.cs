using System;
using System.Collections.Generic;
using System.Linq;
using ECommercePlatform.Products;

namespace ECommercePlatform.Orders
{
    public enum OrderStatus { Created, Paid, Shipped, Delivered, Failed }

    public class Order
    {
        public string Id { get; } = Guid.NewGuid().ToString();
        public string UserId { get; }
        private List<IProduct> ItemsInternal { get; }
        public IReadOnlyList<IProduct> Items => ItemsInternal.AsReadOnly();
        public decimal Total => ItemsInternal.Sum(p => p.Price);
        public OrderStatus Status { get; set; } = OrderStatus.Created;

        public Order(string userId, IEnumerable<IProduct> items)
        {
            UserId = userId ?? throw new ArgumentNullException(nameof(userId));
            ItemsInternal = new List<IProduct>(items ?? Enumerable.Empty<IProduct>());
        }
    }
}
