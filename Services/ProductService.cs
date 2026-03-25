using ECommerceApp.Data;
using ECommerceApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceApp.Services
{
    public class ProductService
    {
        private readonly string _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "Files", "products.json");
        private readonly JsonFileRepository<Product> _repo;

        public ProductService()
        {
            _repo = new JsonFileRepository<Product>(Path.GetFullPath(_filePath));
        }

        public async Task AddProduct()
        {
            EnsureDirectoryExists();
            var products = await _repo.GetAllAsync();

            Console.Write("Name: ");
            var name = Console.ReadLine();

            Console.Write("Price: ");
            var price = decimal.Parse(Console.ReadLine() ?? "0");

            products.Add(new Product
            {
                Id = products.Count + 1,
                Name = name,
                Price = price
            });

            await _repo.SaveAllAsync(products);
        }

        public async Task ViewProducts()
        {
            var products = await _repo.GetAllAsync();

            foreach (var p in products)
                Console.WriteLine($"{p.Id} - {p.Name} - {p.Price}");
        }

        public async Task DeleteProduct()
        {
            EnsureDirectoryExists();
            var products = await _repo.GetAllAsync();

            Console.Write("Enter ID to delete: ");
            int id = int.Parse(Console.ReadLine() ?? "0");

            products.RemoveAll(p => p.Id == id);
            await _repo.SaveAllAsync(products);
        }

        private void EnsureDirectoryExists()
        {
            var directory = Path.GetDirectoryName(Path.GetFullPath(_filePath));
            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory);
        }
    }
}
