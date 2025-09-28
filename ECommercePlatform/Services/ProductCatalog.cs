using System;
using System.Collections.Generic;
using System.Linq;
using ECommercePlatform.Products;

namespace ECommercePlatform.Services
{
    public static class ProductCatalog
    {
        private static readonly List<IProduct> _products = new List<IProduct>();

        public static void AddProduct(IProduct product)
        {
            _products.Add(product);
        }

        public static IProduct? GetProduct(string category, string name)
        {
            return _products.FirstOrDefault(p =>
                p.Category.Equals(category, StringComparison.OrdinalIgnoreCase) &&
                p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        public static IEnumerable<string> GetCategories()
        {
            return _products.Select(p => p.Category).Distinct();
        }

        public static IEnumerable<IProduct> GetProductsByCategory(string category)
        {
            return _products.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
        }
    }
}
