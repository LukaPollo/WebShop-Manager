using System.Collections.Generic;
using WebShop.DTO;

namespace WebShop.Logic
{
    public class ImportResult
    {
        public List<Category> Categories { get; } = new List<Category>();
        public List<Product> Products { get; } = new List<Product>();
        public List<Customer> Customers { get; } = new List<Customer>();
        public List<Order> Orders { get; } = new List<Order>();
        public List<OrderItem> Items { get; } = new List<OrderItem>();
        public List<string> Errors { get; } = new List<string>();
    }
}