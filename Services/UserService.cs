using ECommerceApp.Data;
using ECommerceApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceApp.Services
{
    public  class UserService
    {
        private readonly string _userFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "Files", "users.json");
        private readonly string _addressFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "Files", "addresses.json");
        private readonly JsonFileRepository<User> userRepo;
        private readonly JsonFileRepository<Address> addressRepo;

        public UserService()
        {
            userRepo = new JsonFileRepository<User>(Path.GetFullPath(_userFilePath));
            addressRepo = new JsonFileRepository<Address>(Path.GetFullPath(_addressFilePath));
        }

        public async Task AddUser()
        {
            EnsureDirectoryExists();
            var users = await userRepo.GetAllAsync();
            var addresses = await addressRepo.GetAllAsync();

            Console.Write("Name: ");
            var name = Console.ReadLine();

            Console.Write("Email: ");
            var email = Console.ReadLine();

            var user = new User
            {
                Id = users.Count + 1,
                Name = name,
                Email = email
            };

            users.Add(user);

            
            Console.Write("City: ");
            var city = Console.ReadLine();

            Console.Write("Street: ");
            var street = Console.ReadLine();

            var address = new Address
            {
                Id = addresses.Count + 1,
                UserId = user.Id,
                City = city,
                Street = street
            };

            addresses.Add(address);

            await userRepo.SaveAllAsync(users);
            await addressRepo.SaveAllAsync(addresses);

            Console.WriteLine("User + Address Added!");
        }

        public async Task ViewUsers()
        {
            var users = await userRepo.GetAllAsync();
            var addresses = await addressRepo.GetAllAsync();

            foreach (var user in users)
            {
                var address = addresses.FirstOrDefault(a => a.UserId == user.Id);

                Console.WriteLine($"{user.Id} - {user.Name} - {user.Email}");
                if (address != null)
                    Console.WriteLine($"   Address: {address.City}, {address.Street}");
            }
        }

        public async Task DeleteUser()
        {
            EnsureDirectoryExists();
            var users = await userRepo.GetAllAsync();
            var addresses = await addressRepo.GetAllAsync();

            Console.Write("Enter User ID: ");
            int id = int.Parse(Console.ReadLine());

            users.RemoveAll(u => u.Id == id);
            addresses.RemoveAll(a => a.UserId == id);

            await userRepo.SaveAllAsync(users);
            await addressRepo.SaveAllAsync(addresses);

            Console.WriteLine("User deleted!");
        }

        public async Task UpdateUser()
        {
            EnsureDirectoryExists();
            var users = await userRepo.GetAllAsync();

            Console.Write("Enter User ID: ");
            int id = int.Parse(Console.ReadLine());

            var user = users.FirstOrDefault(u => u.Id == id);

            if (user == null)
            {
                Console.WriteLine("User not found!");
                return;
            }

            Console.Write("New Name: ");
            user.Name = Console.ReadLine();

            Console.Write("New Email: ");
            user.Email = Console.ReadLine();

            await userRepo.SaveAllAsync(users);

            Console.WriteLine("User updated!");
        }

        private void EnsureDirectoryExists()
        {
            var directory = Path.GetDirectoryName(Path.GetFullPath(_userFilePath));
            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory);
        }
    }
}
