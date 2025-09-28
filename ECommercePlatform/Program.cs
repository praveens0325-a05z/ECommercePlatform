using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ECommercePlatform.Products;
using ECommercePlatform.Creational.Singleton;
using ECommercePlatform.Services;
using ECommercePlatform.Decorators;
using ECommercePlatform.Payment;
using ECommercePlatform.Shipping;

namespace ECommercePlatform
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            using IHost host = Host.CreateDefaultBuilder(args)
                .ConfigureServices((ctx, services) =>
                {
                    services.AddLogging(lb => lb.AddConsole());
                    services.AddSingleton<OrderService>();
                    services.AddSingleton<IShippingProvider, ShippingAdapter>();
                    services.AddTransient<CardPayment>();
                    services.AddTransient<UpiPayment>();
                    services.AddTransient<CODPayment>();
                })
                .UseConsoleLifetime()
                .Build();

            var logger = host.Services.GetRequiredService<ILogger<Program>>();
            var orderService = host.Services.GetRequiredService<OrderService>();
            var ctSource = new CancellationTokenSource();
            var token = ctSource.Token;

            PrintBanner();

            while (!token.IsCancellationRequested)
            {
                Console.Write("\n> ");
                var line = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(line)) { await Task.Delay(100); continue; }

                var parts = line.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var cmd = parts[0].ToLowerInvariant();

                try
                {
                    switch (cmd)
                    {
                        case "help":
                            ShowHelp();
                            break;

                        case "categories":
                            ShowCategories();
                            break;

                        case "create":
                            CreateProduct(parts);
                            break;

                        case "addtocart":
                            AddToCart(parts);
                            break;

                        case "showcart":
                            ShowCart(parts);
                            break;

                        case "checkout":
                            await CheckoutAsync(parts, host, orderService, token);
                            break;

                        case "exit":
                            ctSource.Cancel();
                            break;

                        default:
                            Console.WriteLine("❌ Unknown command. Type 'help' to see commands.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Command failed");
                    Console.WriteLine("❌ Error: " + ex.Message);
                }
            }

            Console.WriteLine("\n👋 Shutting down...");
            await host.StopAsync();
        }

        static void PrintBanner()
        {
            Console.WriteLine("==============================================");
            Console.WriteLine("      🛍️  E-COMMERCE DEMO PLATFORM  🛍️      ");
            Console.WriteLine("==============================================\n");
            Console.WriteLine("Type 'help' to see available commands.\n");
        }

        static void ShowHelp()
        {
            Console.WriteLine("📜 Commands:");
            Console.WriteLine(" categories                             - List all product categories");
            Console.WriteLine(" create <category> <name> <price>       - Add a product to catalog");
            Console.WriteLine(" addtocart <userId> <category> <name>   - Add product to user's cart");
            Console.WriteLine(" showcart <userId>                       - Show items in user's cart");
            Console.WriteLine(" checkout <userId> <method:card|upi|cod>- Checkout and pay for cart");
            Console.WriteLine(" exit                                    - Exit the application");
        }

        static void ShowCategories()
{
    var categories = ProductCatalog.GetCategories().ToList();
    if (!categories.Any())
    {
        Console.WriteLine("❌ No categories found. Please create products first using 'create <category> <name> <price>'.");
        return;
    }

    Console.WriteLine("==============================================");
    Console.WriteLine("📂 Available Categories & Products");
    Console.WriteLine("==============================================");

    foreach (var cat in categories)
    {
        string icon = cat.ToLower() switch
        {
            "electronics" => "💻",
            "furniture"   => "🪑",
            "clothing"    => "👕",
            "grocery"     => "🍎",
            _             => "📦"
        };

        Console.WriteLine($"{icon} {cat}");
        var products = ProductCatalog.GetProductsByCategory(cat);
        foreach (var prod in products)
        {
            Console.WriteLine($"   - {prod.Name} (₹{prod.Price:N2})");
        }
        Console.WriteLine();
    }
}

        static void CreateProduct(string[] parts)
        {
            if (parts.Length < 4) { Console.WriteLine("❌ Usage: create <category> <name> <price>"); return; }
            var category = parts[1];
            var name = parts[2];
            if (!decimal.TryParse(parts[3], out var price)) { Console.WriteLine("❌ Invalid price"); return; }
            var product = ProductFactory.CreateProduct(category, name, price);
            ProductCatalog.AddProduct(product);
            Console.WriteLine($"✅ Created {product.Name} ({product.Id}) - ₹ {product.Price:N2}");
        }

        static void AddToCart(string[] parts)
        {
            if (parts.Length < 4) { Console.WriteLine("❌ Usage: addtocart <userId> <category> <name>"); return; }
            var user = parts[1];
            var category = parts[2];
            var name = parts[3];
            var product = ProductCatalog.GetProduct(category, name);
            if (product == null) { Console.WriteLine("❌ Product not found in catalog"); return; }
            CartManager.Instance.AddToCart(user, product);
            Console.WriteLine($"🛒 Added {product.Name} to {user}'s cart");
        }

        static void ShowCart(string[] parts)
        {
            if (parts.Length < 2) { Console.WriteLine("❌ Usage: showcart <userId>"); return; }
            var user = parts[1];
            var items = CartManager.Instance.GetCart(user);
            if (!items.Any()) { Console.WriteLine("🛒 Cart is empty!"); return; }
            Console.WriteLine($"🛍️ Cart for {user}:");
            foreach (var it in items)
                Console.WriteLine($"- {it.Name} ({it.Price:N2})");
        }

        static async Task CheckoutAsync(string[] parts, IHost host, OrderService orderService, CancellationToken token)
        {
            if (parts.Length < 3) { Console.WriteLine("❌ Usage: checkout <userId> <method>"); return; }
            var user = parts[1];
            var method = parts[2].ToLowerInvariant();
            var order = orderService.CreateOrder(user);

            if (!order.Items.Any()) { Console.WriteLine("❌ Cart is empty!"); return; }

            // Gift decoration for first item
            var first = order.Items[0];
            var decorated = new GiftWrapDecorator(first);
            Console.WriteLine($"🎁 Decorated first item: {decorated.Name} => ₹ {decorated.Price:N2}");

            // Resolve payment strategy
            IPaymentStrategy payment = method switch
            {
                "card" => host.Services.GetRequiredService<CardPayment>(),
                "upi"  => host.Services.GetRequiredService<UpiPayment>(),
                "cod"  => host.Services.GetRequiredService<CODPayment>(),
                _      => null
            };
            if (payment == null) { Console.WriteLine("❌ Unknown payment method"); return; }

            var success = await orderService.CheckoutAsync(order, payment, token);
            Console.WriteLine(success ? "✅ Checkout complete!" : "❌ Checkout failed!");
        }
    }
}
