using ECommerceApp.Data;
using ECommerceApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceApp.Services
{
    public class OrderService
    {
        private readonly string _orderFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "Files", "orders.json");
        private readonly string _itemFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "Files", "orderItems.json");
        private readonly string _productFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "Files", "products.json");
        private readonly JsonFileRepository<Order> orderRepo;
        private readonly JsonFileRepository<OrderItem> itemRepo;
        private readonly JsonFileRepository<Product> productRepo;

        public OrderService()
        {
            orderRepo = new JsonFileRepository<Order>(Path.GetFullPath(_orderFilePath));
            itemRepo = new JsonFileRepository<OrderItem>(Path.GetFullPath(_itemFilePath));
            productRepo = new JsonFileRepository<Product>(Path.GetFullPath(_productFilePath));
        }

        public async Task CreateOrder()
        {
            EnsureDirectoryExists();
            var orders = await orderRepo.GetAllAsync();
            var items = await itemRepo.GetAllAsync();
            var products = await productRepo.GetAllAsync();

            Console.Write("Enter UserId: ");
            int userId = int.Parse(Console.ReadLine() ?? "0");

            var order = new Order
            {
                Id = orders.Count + 1,
                UserId = userId,
                OrderDate = DateTime.Now
            };

            orders.Add(order);

            while (true)
            {
                Console.Write("Enter ProductId (0 to stop): ");
                int pid = int.Parse(Console.ReadLine() ?? "0");

                if (pid == 0) break;

                Console.Write("Quantity: ");
                int qty = int.Parse(Console.ReadLine() ?? "0");

                items.Add(new OrderItem
                {
                    Id = items.Count + 1,
                    OrderId = order.Id,
                    ProductId = pid,
                    Quantity = qty
                });
            }

            await orderRepo.SaveAllAsync(orders);
            await itemRepo.SaveAllAsync(items);

            Console.WriteLine("Order Created!");
        }

        public async Task ViewOrders()
        {
            var orders = await orderRepo.GetAllAsync();
            var items = await itemRepo.GetAllAsync();
            var products = await productRepo.GetAllAsync();

            foreach (var order in orders)
            {
                var total = items
                    .Where(i => i.OrderId == order.Id)
                    .Join(products,
                        i => i.ProductId,
                        p => p.Id,
                        (i, p) => i.Quantity * p.Price)
                    .Sum();

                Console.WriteLine($"Order {order.Id} | Total: {total}");
            }
        }

        private void EnsureDirectoryExists()
        {
            var directory = Path.GetDirectoryName(Path.GetFullPath(_orderFilePath));
            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory);
        }
    }
}
