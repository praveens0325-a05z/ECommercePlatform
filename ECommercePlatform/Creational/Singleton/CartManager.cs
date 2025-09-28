using System.Collections.Generic;
using ECommercePlatform.Products;

namespace ECommercePlatform.Creational.Singleton
{
    public sealed class CartManager
    {
        private static readonly CartManager _instance = new();
        public static CartManager Instance => _instance;

        private readonly Dictionary<string, List<IProduct>> _carts = new();

        private CartManager() { }

        public void AddToCart(string userId, IProduct product)
        {
            if (!_carts.ContainsKey(userId)) _carts[userId] = new List<IProduct>();
            _carts[userId].Add(product);
        }

        public List<IProduct> GetCart(string userId)
        {
            return _carts.ContainsKey(userId) ? new List<IProduct>(_carts[userId]) : new List<IProduct>();
        }

        public void ClearCart(string userId)
        {
            if (_carts.ContainsKey(userId)) _carts[userId].Clear();
        }
    }
}
