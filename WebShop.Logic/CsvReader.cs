using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebShop.DTO;

namespace WebShop.Logic
{
    public class CsvReader
    {
        public static List<Product> ReadProductsCsv(string path)
        {
            var products = new List<Product>();

            using (var olvasott = new StreamReader(path))
            {
                olvasott.ReadLine();

                while (!olvasott.EndOfStream)
                {
                    string row = olvasott.ReadLine();
                    string[] splittedrow = row.Split(';');

                    decimal.TryParse(splittedrow[4], out decimal listPrice);

                    var prod = new Product
                    {
                        ProductCode = splittedrow[0],
                        ProductName = splittedrow[1],
                        Category = new Category { CategoryName = splittedrow[2] },
                        Unit = splittedrow[3],
                        ListPrice = listPrice
                    };

                    products.Add(prod);
                }
                return products;
            }
        }

        public static List<Order> ReadOrdersCsv(string path)
        {
            var orders = new List<Order>();

            using (var olvasott = new StreamReader(path))
            {
                olvasott.ReadLine();

                while (!olvasott.EndOfStream)
                {
                    string row = olvasott.ReadLine();
                    string[] splittedrow = row.Split(';');

                    DateTime.TryParse(splittedrow[1], out DateTime date);
                    int.TryParse(splittedrow[6], out int quantity);
                    decimal.TryParse(splittedrow[7], out decimal unitPrice);

                    var customer = new Customer
                    {
                        Email = splittedrow[2],
                        CustomerName = splittedrow[3],
                        City = splittedrow[4]
                    };

                    var order = orders.FirstOrDefault(o => o.OrderNumber == splittedrow[0]);
                    if (order == null)
                    {
                        order = new Order
                        {
                            OrderNumber = splittedrow[0],
                            OrderDate = date,
                            Customer = customer,
                            Items = new List<OrderItem>()
                        };
                        orders.Add(order);
                    }

                    var item = new OrderItem
                    {
                        Order = order,
                        Product = new Product { ProductCode = splittedrow[5] },
                        Quantity = quantity,
                        UnitPrice = unitPrice
                    };

                    order.Items.Add(item);
                }
                return orders;
            }
        }
    }
}
