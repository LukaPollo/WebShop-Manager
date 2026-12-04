using System.Collections.Generic;
using System.Linq;
using WebShop.DTO;

namespace WebShop.Logic
{
    public class ImportService
    {
        public ImportResult ImportServices(List<Product> rawProducts, List<OrderItem> rawItems)
        {
            var result = new ImportResult();
            var categories = new Dictionary<string, Category>();
            var products = new Dictionary<string, Product>();
            var customers = new Dictionary<string, Customer>();
            var orders = new Dictionary<string, Order>();

            foreach (var raw in rawProducts)
            {
                if (products.ContainsKey(raw.ProductCode))
                {
                    result.Errors.Add($"Duplicate product code: " + raw.ProductCode);
                    continue;
                }

                string catName = raw.Category.CategoryName;
                if (!categories.TryGetValue(catName, out Category cat))
                {
                    cat = new Category { CategoryName = catName };
                    categories[catName] = cat;
                    result.Categories.Add(cat);
                }

                raw.Category = cat;        
                products[raw.ProductCode] = raw;
                result.Products.Add(raw);
            }

            foreach (var raw in rawItems)
            {
                string code = raw.Product.ProductCode;
                if (!products.TryGetValue(code, out Product product))
                {
                    continue;
                }

                string email = raw.Order.Customer.Email;
                if (!customers.TryGetValue(email, out Customer customer))
                {
                    customer = raw.Order.Customer;
                    customers[email] = customer;
                    result.Customers.Add(customer);
                }

                string number = raw.Order.OrderNumber;
                if (!orders.TryGetValue(number, out Order order))
                {
                    order = new Order
                    {
                        OrderNumber = number,
                        OrderDate = raw.Order.OrderDate,
                        Customer = customer
                    };
                    orders[number] = order;
                    result.Orders.Add(order);
                }

                var item = new OrderItem
                {
                    Order = order,
                    Product = product,
                    Quantity = raw.Quantity,
                    UnitPrice = raw.UnitPrice
                };
                result.Items.Add(item);
            }

            return result;
        }
    }
}