using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebShop.Logic;
using WebShop.DTO;

namespace WebShopManager
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Order> listOrder = CsvReader.ReadOrdersCsv(@"C:\Users\podluk956\Downloads\WebShop-Manager\WebShop.Logic\Data\orders.csv");

            foreach (var order in listOrder)
            {
                Console.WriteLine($"{order.OrderNumber} {order.OrderDate:yyyy-MM-dd} {order.Customer.CustomerName} {order.Customer.Email} Items: {order.Items.Count}");
            }

            List<Product> listProduct = CsvReader.ReadProductsCsv(@"C:\Users\podluk956\Downloads\WebShop-Manager\WebShop.Logic\Data\products.csv");
            foreach (var product in listProduct)
            {
                Console.WriteLine($"{product.ProductCode} {product.ProductName} {product.Category.CategoryName} {product.Unit} {product.ListPrice}");
            }

            Console.ReadKey();
        }

    }
}
