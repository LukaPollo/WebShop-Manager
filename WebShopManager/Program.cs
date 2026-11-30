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
            List<OrderItem> listOrderItems = CsvReader.ReadOrdersCsv(@"C:\Users\podluk956\Downloads\WebShop-Manager\WebShop.Logic\Data\orders.csv");

            foreach (var item in listOrderItems)
            {
                Console.WriteLine($"{item.Order.OrderNumber} {item.Order.OrderDate:yyyy-MM-dd} {item.Order.Customer.CustomerName} {item.Order.Customer.Email} | {item.Product.ProductCode} ({item.Quantity} db)");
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
