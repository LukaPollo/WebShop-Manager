
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using WebShop.DTO;

namespace WebShop.Logic
{
    public class DatabaseService
    {
        //
        // IMPORT
        //
        public static bool DatabaseServiceFun(string dbPath, ImportResult data)
        {
            using (MySqlConnection connection = new MySqlConnection(dbPath))
            {
                connection.Open();

                using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    string categoriesQuery = "INSERT IGNORE INTO Categories (CategoryName) VALUES (@CategoryName)";
                    string productsQuery = "INSERT IGNORE INTO Products (ProductCode, ProductName, CategoryId, Unit, ListPrice) VALUES (@ProductCode, @ProductName, (SELECT CategoryId FROM Categories WHERE CategoryName = @CategoryName), @Unit, @ListPrice)";
                    string customersQuery = "INSERT IGNORE INTO Customers (Email, CustomerName, City) VALUES (@Email, @CustomerName, @City)";
                    string ordersQuery = "INSERT IGNORE INTO Orders (OrderNumber, OrderDate, CustomerId, Status) VALUES (@OrderNumber, @OrderDate, (SELECT CustomerId FROM Customers WHERE Email = @Email), 'New')";
                    string orderItemsQuery = "INSERT IGNORE INTO OrderItems (OrderId, ProductId, Quantity, UnitPrice) VALUES ((SELECT OrderId FROM Orders WHERE OrderNumber = @OrderNumber), (SELECT ProductId FROM Products WHERE ProductCode = @ProductCode), @Quantity, @UnitPrice)";

                    //
                    // CATEGORIES
                    //
                    using (MySqlCommand command = new MySqlCommand(categoriesQuery, connection))
                    {
                        command.Transaction = transaction;
                        command.Parameters.Add("@CategoryName", MySqlDbType.VarChar);

                        foreach (var category in data.Categories)
                        {
                            command.Parameters["@CategoryName"].Value = category.CategoryName;
                            command.ExecuteNonQuery();
                        }
                    }
                    
                    //
                    // PRODUCTS
                    //
                    using (MySqlCommand command = new MySqlCommand(productsQuery, connection))
                    {
                        command.Transaction = transaction;
                        command.Parameters.Add("@ProductCode", MySqlDbType.VarChar);
                        command.Parameters.Add("@ProductName", MySqlDbType.VarChar);
                        command.Parameters.Add("@CategoryName", MySqlDbType.VarChar);
                        command.Parameters.Add("@Unit", MySqlDbType.VarChar);
                        command.Parameters.Add("@ListPrice", MySqlDbType.Decimal);

                        foreach (var product in data.Products)
                        {
                            command.Parameters["@ProductCode"].Value = product.ProductCode;
                            command.Parameters["@ProductName"].Value = product.ProductName;
                            command.Parameters["@CategoryName"].Value = product.Category.CategoryName;
                            command.Parameters["@Unit"].Value = product.Unit;
                            command.Parameters["@ListPrice"].Value = product.ListPrice;
                            command.ExecuteNonQuery();
                        }
                    }

                    //
                    // CUSTOMERS
                    //
                    using (MySqlCommand command = new MySqlCommand(customersQuery, connection))
                    {
                        command.Transaction = transaction;
                        command.Parameters.Add("@Email", MySqlDbType.VarChar);
                        command.Parameters.Add("@CustomerName", MySqlDbType.VarChar);
                        command.Parameters.Add("@City", MySqlDbType.VarChar);

                        foreach (var customer in data.Customers)
                        {
                            command.Parameters["@Email"].Value = customer.Email;
                            command.Parameters["@CustomerName"].Value = customer.CustomerName;
                            command.Parameters["@City"].Value = customer.City;
                            command.ExecuteNonQuery();
                        }
                    }

                    //
                    // ORDERS
                    //
                    using (MySqlCommand command = new MySqlCommand(ordersQuery, connection))
                    {
                        command.Transaction = transaction;
                        command.Parameters.Add("@OrderNumber", MySqlDbType.VarChar);
                        command.Parameters.Add("@OrderDate", MySqlDbType.Date);
                        command.Parameters.Add("@Email", MySqlDbType.VarChar);

                        foreach (var order in data.Orders)
                        {
                            command.Parameters["@OrderNumber"].Value = order.OrderNumber;
                            command.Parameters["@OrderDate"].Value = order.OrderDate;
                            command.Parameters["@Email"].Value = order.Customer.Email;
                            command.ExecuteNonQuery();
                        }
                    }

                    //
                    // ORDER ITEMS
                    //
                    using (MySqlCommand command = new MySqlCommand(orderItemsQuery, connection))
                    {
                        command.Transaction = transaction;
                        command.Parameters.Add("@OrderNumber", MySqlDbType.VarChar);
                        command.Parameters.Add("@ProductCode", MySqlDbType.VarChar);
                        command.Parameters.Add("@Quantity", MySqlDbType.Int32);
                        command.Parameters.Add("@UnitPrice", MySqlDbType.Decimal);

                        foreach (var item in data.Items)
                        {
                            command.Parameters["@OrderNumber"].Value = item.Order.OrderNumber;
                            command.Parameters["@ProductCode"].Value = item.Product.ProductCode;
                            command.Parameters["@Quantity"].Value = item.Quantity;
                            command.Parameters["@UnitPrice"].Value = item.UnitPrice;
                            command.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }

                return true;
            }
        }

        public static int CountRows(string dbPath, string table)
        {
            string[] allowedTables = { "Categories", "Products", "Customers", "Orders", "OrderItems" };

            using (MySqlConnection connection = new MySqlConnection(dbPath))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand("SELECT COUNT(*) FROM " + table, connection))
                {
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        private static Product ReadProduct(MySqlDataReader reader)
        {
            return new Product
            {
                ProductCode = reader.GetString("ProductCode"),
                ProductName = reader.GetString("ProductName"),
                Category = new Category { CategoryName = reader.GetString("CategoryName") },
                ListPrice = reader.GetDecimal("ListPrice")
            };
        }

        //
        // 1. feladat
        //
        public static Product GetProductByPrice(string dbPath, bool mostExpensive)
        {
            string sortOrder = mostExpensive ? "DESC" : "ASC";
            string query = "SELECT Products.ProductCode, Products.ProductName, Categories.CategoryName, Products.ListPrice FROM Products JOIN Categories ON Products.CategoryId = Categories.CategoryId ORDER BY Products.ListPrice " + sortOrder + " LIMIT 1";

            using (MySqlConnection connection = new MySqlConnection(dbPath))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(query, connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return ReadProduct(reader);
                    }

                    return null;
                }
            }
        }

        public static decimal GetAveragePrice(string dbPath)
        {
            using (MySqlConnection connection = new MySqlConnection(dbPath))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand("SELECT AVG(ListPrice) FROM Products", connection))
                {
                    object result = command.ExecuteScalar();
                    return Convert.ToDecimal(result);
                }
            }
        }

        //
        // 2. feladat
        //
        public static List<(Order order, decimal total)> GetOrderTotals(string dbPath)
        {
            var results = new List<(Order order, decimal total)>();
            string query = "SELECT Orders.OrderNumber, Orders.OrderDate, Customers.CustomerName, SUM(OrderItems.Quantity * OrderItems.UnitPrice) AS Total FROM Orders JOIN Customers ON Orders.CustomerId = Customers.CustomerId JOIN OrderItems ON Orders.OrderId = OrderItems.OrderId GROUP BY Orders.OrderId, Orders.OrderNumber, Orders.OrderDate, Customers.CustomerName";

            using (MySqlConnection connection = new MySqlConnection(dbPath))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(query, connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var order = new Order
                        {
                            OrderNumber = reader.GetString("OrderNumber"),
                            OrderDate = reader.GetDateTime("OrderDate"),
                            Customer = new Customer { CustomerName = reader.GetString("CustomerName") }
                        };

                        results.Add((order, reader.GetDecimal("Total")));
                    }
                }
            }

            return results;
        }

        //
        // 3. feladat
        //
        public static List<(Customer customer, int orderCount, decimal total)> GetCustomerTotals(string dbPath)
        {
            var results = new List<(Customer customer, int orderCount, decimal total)>();
            string query = "SELECT Customers.CustomerName, Customers.Email, Customers.City, COUNT(DISTINCT Orders.OrderId) AS OrderCount, SUM(OrderItems.Quantity * OrderItems.UnitPrice) AS Total FROM Customers JOIN Orders ON Customers.CustomerId = Orders.CustomerId JOIN OrderItems ON Orders.OrderId = OrderItems.OrderId GROUP BY Customers.CustomerId, Customers.CustomerName, Customers.Email, Customers.City ORDER BY Total DESC";

            using (MySqlConnection connection = new MySqlConnection(dbPath))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(query, connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var customer = new Customer
                        {
                            CustomerName = reader.GetString("CustomerName"),
                            Email = reader.GetString("Email"),
                            City = reader.GetString("City")
                        };

                        results.Add((customer, reader.GetInt32("OrderCount"), reader.GetDecimal("Total")));
                    }
                }
            }

            return results;
        }

        //
        // 4. feladat
        //
        public static List<Product> GetProductsFiltered(string dbPath, decimal minPrice, decimal maxPrice, bool ascending)
        {
            var results = new List<Product>();
            string sortOrder = ascending ? "ASC" : "DESC";
            string query = "SELECT Products.ProductCode, Products.ProductName, Categories.CategoryName, Products.ListPrice FROM Products JOIN Categories ON Products.CategoryId = Categories.CategoryId WHERE Products.ListPrice BETWEEN @Min AND @Max ORDER BY Products.ListPrice " + sortOrder;

            using (MySqlConnection connection = new MySqlConnection(dbPath))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.Add("@Min", MySqlDbType.Decimal).Value = minPrice;
                    command.Parameters.Add("@Max", MySqlDbType.Decimal).Value = maxPrice;

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            results.Add(ReadProduct(reader));
                        }
                    }
                }
            }

            return results;
        }

        //
        // 5. feladat
        //
        public static Customer GetCustomerByEmail(string dbPath, string email)
        {
            using (MySqlConnection connection = new MySqlConnection(dbPath))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand("SELECT CustomerName, Email, City FROM Customers WHERE Email = @Email", connection))
                {
                    command.Parameters.Add("@Email", MySqlDbType.VarChar).Value = email;

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Customer
                            {
                                CustomerName = reader.GetString("CustomerName"),
                                Email = reader.GetString("Email"),
                                City = reader.GetString("City")
                            };
                        }

                        return null;
                    }
                }
            }
        }

        public static List<(Order order, int itemCount, decimal total)> GetOrdersByEmail(string dbPath, string email)
        {
            var results = new List<(Order order, int itemCount, decimal total)>();
            string query = "SELECT Orders.OrderNumber, Orders.OrderDate, COUNT(OrderItems.ProductId) AS ItemCount, SUM(OrderItems.Quantity * OrderItems.UnitPrice) AS Total FROM Orders JOIN Customers ON Orders.CustomerId = Customers.CustomerId JOIN OrderItems ON Orders.OrderId = OrderItems.OrderId WHERE Customers.Email = @Email GROUP BY Orders.OrderId, Orders.OrderNumber, Orders.OrderDate ORDER BY Orders.OrderDate ASC";

            using (MySqlConnection connection = new MySqlConnection(dbPath))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.Add("@Email", MySqlDbType.VarChar).Value = email;

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var order = new Order
                            {
                                OrderNumber = reader.GetString("OrderNumber"),
                                OrderDate = reader.GetDateTime("OrderDate")
                            };

                            results.Add((order, reader.GetInt32("ItemCount"), reader.GetDecimal("Total")));
                        }
                    }
                }
            }

            return results;
        }

        //
        // 6. feladat
        //
        public static decimal GetTotalRevenue(string dbPath)
        {
            using (MySqlConnection connection = new MySqlConnection(dbPath))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand("SELECT SUM(Quantity * UnitPrice) FROM OrderItems", connection))
                {
                    object result = command.ExecuteScalar();
                    return result == DBNull.Value ? 0 : Convert.ToDecimal(result);
                }
            }
        }

        public static (string name, int quantity) GetMostPopularProduct(string dbPath)
        {
            string query = "SELECT Products.ProductName, SUM(OrderItems.Quantity) AS Sold FROM OrderItems JOIN Products ON OrderItems.ProductId = Products.ProductId GROUP BY Products.ProductId, Products.ProductName ORDER BY Sold DESC LIMIT 1";

            using (MySqlConnection connection = new MySqlConnection(dbPath))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(query, connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return (reader.GetString("ProductName"), reader.GetInt32("Sold"));
                    }

                    return ("-", 0);
                }
            }
        }

        public static (string name, int orderCount) GetMostActiveCustomer(string dbPath)
        {
            string query = "SELECT Customers.CustomerName, COUNT(Orders.OrderId) AS OrderCount FROM Customers JOIN Orders ON Customers.CustomerId = Orders.CustomerId GROUP BY Customers.CustomerId, Customers.CustomerName ORDER BY OrderCount DESC LIMIT 1";

            using (MySqlConnection connection = new MySqlConnection(dbPath))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(query, connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return (reader.GetString("CustomerName"), reader.GetInt32("OrderCount"));
                    }

                    return ("-", 0);
                }
            }
        }
        //
        // Winforms table data
        //
        public static List<Category> ReadCategories(string dbPath)
        {
            var categories = new List<Category>();

            using (MySqlConnection connection = new MySqlConnection(dbPath))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(
                    "SELECT * FROM Categories", connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        categories.Add(new Category
                        {
                            CategoryId = reader.GetInt32("CategoryId"),
                            CategoryName = reader.GetString("CategoryName")
                        });
                    }
                }
            }

            return categories;
        }

        public static List<Product> ReadProducts(string dbPath)
        {
            var products = new List<Product>();

            string query = "SELECT Products.ProductId, Products.ProductCode, Products.ProductName, Categories.CategoryName, Products.Unit, Products.ListPrice FROM Products JOIN Categories ON Products.CategoryId = Categories.CategoryId";
            using (MySqlConnection connection = new MySqlConnection(dbPath))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(query, connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(new Product
                        {
                            ProductId = reader.GetInt32("ProductId"),
                            ProductCode = reader.GetString("ProductCode"),
                            ProductName = reader.GetString("ProductName"),
                            Category = new Category
                            {
                                CategoryName = reader.GetString("CategoryName")
                            },
                            Unit = reader.GetString("Unit"),
                            ListPrice = reader.GetDecimal("ListPrice")
                        });
                    }
                }
            }

            return products;
        }

        public static List<Customer> ReadCustomers(string dbPath)
        {
            var customers = new List<Customer>();

            using (MySqlConnection connection = new MySqlConnection(dbPath))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand( "SELECT CustomerId, Email, CustomerName, City FROM Customers", connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        customers.Add(new Customer
                        {
                            CustomerId = reader.GetInt32("CustomerId"),
                            Email = reader.GetString("Email"),
                            CustomerName = reader.GetString("CustomerName"),
                            City = reader.GetString("City")
                        });
                    }
                }
            }

            return customers;
        }

        public static List<Order> ReadOrders(string dbPath)
        {
            var orders = new List<Order>();

            string query = "SELECT Orders.OrderId, Orders.OrderNumber, Orders.OrderDate, Customers.CustomerId, Customers.CustomerName, Customers.Email, Customers.City FROM Orders JOIN Customers ON Orders.CustomerId = Customers.CustomerId";
            using (MySqlConnection connection = new MySqlConnection(dbPath))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(query, connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        orders.Add(new Order
                        {
                            OrderId = reader.GetInt32("OrderId"),
                            OrderNumber = reader.GetString("OrderNumber"),
                            OrderDate = reader.GetDateTime("OrderDate"),
                            Customer = new Customer
                            {
                                CustomerName = reader.GetString("CustomerName"),
                                Email = reader.GetString("Email"),
                                City = reader.GetString("City")
                            }
                        });
                    }
                }
            }

            return orders;
        }

    }
}
