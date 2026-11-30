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
            string dbPath = "server=localhost;port=33047;database=webshop;uid=root";
            Console.WriteLine("=========================================\r\n            WEBSHOP MANAGER\r\n=========================================");
            Console.WriteLine("1. CSV-adatok importálása\r\n2. Kimutatások\r\n0. Kilépés");
            Console.Write("Válassz műveletet: ");
            int UserInput = int.Parse(Console.ReadLine());

            if (UserInput == 1)
            {
                Console.WriteLine("========================================\r\n            IMPORT EREDMENY\r\n=========================================\r\n");

                if (DatabaseService.DatabaseServiceFun(dbPath))
                {
                    Console.WriteLine("-----------------------------------------\r\nAdatbazisba mentes: SIKERES\r\n-----------------------------------------\r\n");
                }

                //                          correct csv output test (ghostcode)
                //List<OrderItem> listOrderItems = CsvReader.ReadOrdersCsv(@"C:\Users\podluk956\Downloads\WebShop-Manager\WebShop.Logic\Data\orders.csv");

                //foreach (var item in listOrderItems)
                //{
                //    Console.WriteLine($"{item.Order.OrderNumber} {item.Order.OrderDate:yyyy-MM-dd} {item.Order.Customer.CustomerName} {item.Order.Customer.Email} | {item.Product.ProductCode} ({item.Quantity} db)");
                //}

                //List<Product> listProduct = CsvReader.ReadProductsCsv(@"C:\Users\podluk956\Downloads\WebShop-Manager\WebShop.Logic\Data\products.csv");
                //foreach (var product in listProduct)
                //{
                //    Console.WriteLine($"{product.ProductCode} {product.ProductName} {product.Category.CategoryName} {product.Unit} {product.ListPrice}");
                //}
            }
                Console.ReadKey();
        }

    }
}
