using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using WebShop.DTO;
using WebShop.Logic;

namespace WebShop.Tests
{
    [TestClass]
    public class ImportServiceTests
    {
        private Product CreateProduct(string code)
        {
            return new Product
            {
                ProductCode = code,
                ProductName = "Test product",
                Category = new Category { CategoryName = "Test category" },
                Unit = "db",
                ListPrice = 5990
            };
        }

        private OrderItem CreateOrderItem(string orderNumber, string email, string productCode)
        {
            return new OrderItem
            {
                Order = new Order
                {
                    OrderNumber = orderNumber,
                    OrderDate = new DateTime(2026, 9, 10),
                    Customer = new Customer
                    {
                        Email = email,
                        CustomerName = "Test customer",
                        City = "Budapest"
                    }
                },
                Product = new Product { ProductCode = productCode },
                Quantity = 1,
                UnitPrice = 5990
            };
        }

        [TestMethod]
        public void ImportService_GroupOrders()
        {
            var products = new List<Product>
            {
                CreateProduct("P001"),
                CreateProduct("P002")
            };

            var items = new List<OrderItem>
            {
                CreateOrderItem("ORD001", "anna@email.hu", "P001"),
                CreateOrderItem("ORD001", "anna@email.hu", "P002")
            };

            var service = new ImportService();
            var result = service.ImportServices(products, items);

            Assert.AreEqual(1, result.Orders.Count);
            Assert.AreEqual(2, result.Items.Count);
            Assert.AreSame(result.Items[0].Order, result.Items[1].Order);
        }

        [TestMethod]
        public void ImportService_GroupCustomers()
        {
            var products = new List<Product>
            {
                CreateProduct("P001")
            };

            var items = new List<OrderItem>
            {
                CreateOrderItem("ORD001", "anna@email.hu", "P001"),
                CreateOrderItem("ORD002", "anna@email.hu", "P001")
            };

            var service = new ImportService();
            var result = service.ImportServices(products, items);

            Assert.AreEqual(1, result.Customers.Count);
            Assert.AreEqual(2, result.Orders.Count);
        }
    }
}