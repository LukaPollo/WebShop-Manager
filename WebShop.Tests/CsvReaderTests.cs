
using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using WebShop.Logic;

namespace WebShop.Tests
{
    [TestClass]
    public class CsvReaderTests
    {

        [TestMethod]
        public void Test_CsvReader_ReadProducts()
        {
            string folderPath = @"C:\Users\explo\Downloads\WebShop-Manager\WebShop.Tests\Successful_tests";

            Directory.CreateDirectory(folderPath);

            string path = Path.Combine(folderPath, "TestProducts.csv");

            File.WriteAllText(path,
                "ProductCode;ProductName;CategoryName;Unit;ListPrice\n" +
                "P001;Logitech M185;Egerek;db;5990");

            Console.WriteLine("FILE SAVED HERE: " + path);

            Assert.IsTrue(File.Exists(path));

            var products = CsvReader.ReadProductsCsv(path);

            Assert.AreEqual(1, products.Count);
            Assert.AreEqual("P001", products[0].ProductCode);
            Assert.AreEqual("Logitech M185", products[0].ProductName);
            Assert.AreEqual("Egerek", products[0].Category.CategoryName);
            Assert.AreEqual(5990m, products[0].ListPrice);
        }


        [TestMethod]
        public void Test_CsvReader_ReadOrders()
        {
            string folderPath = @"C:\Users\explo\Downloads\WebShop-Manager\WebShop.Tests\Successful_tests";

            Directory.CreateDirectory(folderPath);

            string path = Path.Combine(folderPath, "TestOrders.csv");

            File.WriteAllText(path,"OrderNumber;OrderDate;CustomerEmail;CustomerName;City;ProductCode;Quantity;UnitPrice\n" + "ORD001;2026-09-10;anna@email.hu;Kovacs Anna;Budapest;P001;2;5990");

            var items = CsvReader.ReadOrdersCsv(path);

            Assert.AreEqual(1, items.Count);
            Assert.AreEqual("ORD001", items[0].Order.OrderNumber);
            Assert.AreEqual("anna@email.hu", items[0].Order.Customer.Email);
            Assert.AreEqual("P001", items[0].Product.ProductCode);
            Assert.AreEqual(2, items[0].Quantity);
            Assert.AreEqual(5990m, items[0].UnitPrice);
        }
    }
}
