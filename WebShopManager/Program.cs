using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using WebShop.DTO;
using WebShop.Logic;

namespace WebShopManager
{
    internal class Program
    {
        static string Ft(decimal amount)
        {
            return amount.ToString("N0", new CultureInfo("hu-HU")) + " Ft";
        }

        static void Main(string[] args)
        {
            string dbPath = "server=localhost;port=3306;database=webshop;uid=root";

            while (true)
            {
                Console.WriteLine("\n\n=========================================\r\n            WEBSHOP MANAGER\r\n=========================================");
                Console.WriteLine("1. CSV-adatok importálása\r\n2. Kimutatások\r\n0. Kilépés");
                Console.Write("Válassz műveletet: ");

                int menuChoice = int.Parse(Console.ReadLine());

                if (menuChoice == 1)
                { 
                    string productsPath = "C:\\Users\\explo\\Downloads\\WebShop-Manager\\WebShop.Logic\\Data\\products.csv";
                    string ordersPath = "C:\\Users\\explo\\Downloads\\WebShop-Manager\\WebShop.Logic\\Data\\orders.csv";

                    List<Product> products = CsvReader.ReadProductsCsv(productsPath);
                    List<OrderItem> orderItems = CsvReader.ReadOrdersCsv(ordersPath);
                    ImportResult importData = new ImportService().ImportServices(products, orderItems);

                    if (DatabaseService.DatabaseServiceFun(dbPath, importData))
                    {
                        Console.WriteLine("=========================================\r\n            IMPORT EREDMENY\r\n=========================================\r\n");
                        Console.WriteLine("Termekek szama: " + DatabaseService.CountRows(dbPath, "Products"));
                        Console.WriteLine("Kategoriak szama: " + DatabaseService.CountRows(dbPath, "Categories"));
                        Console.WriteLine("Vasarlok szama: " + DatabaseService.CountRows(dbPath, "Customers"));
                        Console.WriteLine("Rendelesek szama: " + DatabaseService.CountRows(dbPath, "Orders"));
                        Console.WriteLine("Rendelesi tetelek szama: " + DatabaseService.CountRows(dbPath, "OrderItems"));

                        Console.WriteLine("-----------------------------------------\r\nAdatbazisba mentes: SIKERES\r\n-----------------------------------------\r\n");
                        Console.WriteLine("\n\nA feldolgozas befejezodott!");
                        Console.Write("Nyomj ENTER-t a folytatashoz...");
                        Console.ReadLine();
                    }
                }
                else if (menuChoice == 2)
                {
                    while (true)
                    {
                        Console.WriteLine("\n\n=========================================\r\n            KIMUTATASOK\r\n=========================================\r\n");
                        Console.WriteLine("1. Legdragabb es legolcsobb termek\r\n2. Legnagyobb es legkisebb rendeles\r\n3. Vasarlok osszesitett vasarlasa\r\n4. Termekek rendezese es szurese\r\n5. Rendelesek keresese vasarlo alapjan\r\n6. Rendelesi statisztika\r\n0. Vissza");
                        Console.Write("\nValassz muveletet: ");

                        int reportChoice = int.Parse(Console.ReadLine());

                        if (reportChoice == 1)
                        {
                            Console.WriteLine("\n\n=========================================\r\n            TERMEKEK ARSTATISZTIKAJA\r\n=========================================\r\n");

                            Product expensiveProduct = DatabaseService.GetProductByPrice(dbPath, true);
                            Product cheapProduct = DatabaseService.GetProductByPrice(dbPath, false);

                            if (expensiveProduct == null)
                            {
                                Console.WriteLine("Nincs adat az adatbazisban.");
                            }
                            else
                            {
                                Console.WriteLine("\nLEGDRAGABB TERMEK\r\n-----------------------------------------");
                                Console.WriteLine("Termek neve: " + expensiveProduct.ProductName);
                                Console.WriteLine("Kategoriaja: " + expensiveProduct.Category.CategoryName);
                                Console.WriteLine("Ar: " + Ft(expensiveProduct.ListPrice));

                                Console.WriteLine("\nLEGOLCSOBB TERMEK\r\n-----------------------------------------");
                                Console.WriteLine("Termek neve: " + cheapProduct.ProductName);
                                Console.WriteLine("Kategoriaja: " + cheapProduct.Category.CategoryName);
                                Console.WriteLine("Ar: " + Ft(cheapProduct.ListPrice));

                                Console.WriteLine("\n-----------------------------------------");
                                Console.WriteLine("Atlagos termekar: " + Ft(DatabaseService.GetAveragePrice(dbPath)));
                                Console.WriteLine("-----------------------------------------");
                            }
                        }
                        else if (reportChoice == 2)
                        {
                            Console.WriteLine("=========================================\r\n            RENDELESI STATISZTIKA\r\n=========================================");

                            var orderTotals = DatabaseService.GetOrderTotals(dbPath);

                            if (orderTotals.Count == 0)
                            {
                                Console.WriteLine("Nincs adat az adatbazisban.");
                            }
                            else
                            {
                                var biggestOrder = orderTotals.OrderByDescending(order => order.total).First();
                                var smallestOrder = orderTotals.OrderBy(order => order.total).First();

                                Console.WriteLine("\nLEGNAGYOBB RENDELES\r\n-----------------------------------------");
                                Console.WriteLine("Rendelesazonosito: " + biggestOrder.order.OrderNumber);
                                Console.WriteLine("Vasarlo: " + biggestOrder.order.Customer.CustomerName);
                                Console.WriteLine("Datum: " + biggestOrder.order.OrderDate.ToString("yyyy.MM.dd."));
                                Console.WriteLine("Vegosszeg: " + Ft(biggestOrder.total));

                                Console.WriteLine("\nLEGKISEBB RENDELES\r\n-----------------------------------------");
                                Console.WriteLine("Rendelesazonosito: " + smallestOrder.order.OrderNumber);
                                Console.WriteLine("Vasarlo: " + smallestOrder.order.Customer.CustomerName);
                                Console.WriteLine("Datum: " + smallestOrder.order.OrderDate.ToString("yyyy.MM.dd."));
                                Console.WriteLine("Vegosszeg: " + Ft(smallestOrder.total));

                                Console.WriteLine("\n-----------------------------------------");
                                Console.WriteLine("Atlagos rendelesi ertek: " + Ft(orderTotals.Average(order => order.total)));
                                Console.WriteLine("-----------------------------------------");
                            }
                        }
                        else if (reportChoice == 3)
                        {
                            Console.WriteLine("\n\n=========================================\r\n            VASARLOI OSSZESITES\r\n=========================================\r\n");
                            Console.WriteLine("Nev       Telepules       Rendelesek       Osszesen");
                            Console.WriteLine("-------------------------------------------------------------");

                            foreach (var row in DatabaseService.GetCustomerTotals(dbPath))
                            {
                                Console.WriteLine(row.customer.CustomerName+ "\t" + row.customer.City+ "\t" + row.orderCount.ToString()+ "\t" + Ft(row.total));
                            }

                            Console.WriteLine("-------------------------------------------------------------");
                        }
                        else if (reportChoice == 4)
                        {
                            Console.WriteLine("\n\n=========================================\r\n            TERMEKEK SZURESE\r\n=========================================\r\n");
                            Console.Write("Minimum ar (Ft): ");
                            bool minIsValid = decimal.TryParse(Console.ReadLine(), out decimal minPrice);

                            Console.Write("Maximum ar (Ft): ");
                            bool maxIsValid = decimal.TryParse(Console.ReadLine(), out decimal maxPrice);

                            Console.WriteLine("Rendezes:");
                            Console.WriteLine("1 - Novekvo ar szerint\r\n2 - Csokkeno ar szerint");
                            Console.Write("Valasztas: ");

                            bool sortIsValid = int.TryParse(Console.ReadLine(), out int sortChoice);


                            var foundProducts = DatabaseService.GetProductsFiltered(dbPath, minPrice, maxPrice, sortChoice == 1);

                            Console.WriteLine("\n\n=========================================\r\n            TALALATOK\r\n=========================================\r\n");
                            Console.WriteLine("Kod       Termek neve       Kategoria       Ar");
                            Console.WriteLine("------------------------------------------------------");

                            foreach (Product product in foundProducts)
                            {
                                Console.WriteLine(product.ProductCode + "\t" + product.ProductName + "\t" + product.Category.CategoryName + "\t" + product.ListPrice.ToString("N0", new CultureInfo("hu-HU")));
                            }

                            Console.WriteLine("------------------------------------------------------");
                            Console.WriteLine("Talalatok szama: " + foundProducts.Count);
                            
                        }
                        else if (reportChoice == 5)
                        {
                            Console.WriteLine("\n\n=========================================\r\n            VASARLOI RENDELESEK\r\n=========================================\r\n");
                            Console.WriteLine("Add meg a vasarlo e-mail-cimet:");

                            string email = Console.ReadLine();
                            Customer customer = DatabaseService.GetCustomerByEmail(dbPath, email);

                            if (customer == null)
                            {
                                Console.WriteLine("Nem letezik ilyen e-mail-cimu vasarlo!");
                            }
                            else
                            {
                                var customerOrders = DatabaseService.GetOrdersByEmail(dbPath, email);

                                Console.WriteLine("Vasarlo: " + customer.CustomerName);
                                Console.WriteLine("Telepules: " + customer.City);

                                Console.WriteLine("---------------------------------------------------------");
                                Console.WriteLine("Rendeles      Datum      Termekek szama      Vegosszeg");
                                Console.WriteLine("---------------------------------------------------------");

                                foreach (var order in customerOrders)
                                {
                                    Console.WriteLine(order.order.OrderNumber + "\t" + order.order.OrderDate.ToString("yyyy.MM.dd.") + "\t" + order.itemCount + "\t" + Ft(order.total));
                                }

                                Console.WriteLine("---------------------------------------------------------");
                                Console.WriteLine("Rendelesek szama: " + customerOrders.Count);
                                Console.WriteLine("Osszes vasarlas: " + Ft(customerOrders.Sum(order => order.total)));
                                Console.WriteLine("---------------------------------------------------------");
                            }
                        }
                        else if (reportChoice == 6)
                        {
                            Console.WriteLine("\n\n=========================================\r\n            WEBSHOP SZTATISZTIKA\r\n=========================================\r\n");

                            int orderCount = DatabaseService.CountRows(dbPath, "Orders");
                            decimal totalRevenue = DatabaseService.GetTotalRevenue(dbPath);

                            Console.WriteLine("Osszes rendeles: " + orderCount);
                            Console.WriteLine("Osszes rendelesi tetel: " + DatabaseService.CountRows(dbPath, "OrderItems"));
                            Console.WriteLine("Osszes bevetel: " + Ft(totalRevenue));
                            Console.WriteLine("Atlagos rendelesi ertek: " + Ft(totalRevenue / orderCount));

                            var popularProduct = DatabaseService.GetMostPopularProduct(dbPath);

                            Console.WriteLine("---------------------------------------------------------");
                            Console.WriteLine("LEGNEPSZERUBB TERMEK");
                            Console.WriteLine("---------------------------------------------------------");
                            Console.WriteLine(popularProduct.name);
                            Console.WriteLine("Eladott mennyiseg: " + popularProduct.quantity + " db");

                            var activeCustomer = DatabaseService.GetMostActiveCustomer(dbPath);

                            Console.WriteLine("---------------------------------------------------------");
                            Console.WriteLine("LEGAKTIVABB VASARLO");
                            Console.WriteLine("---------------------------------------------------------");
                            Console.WriteLine(activeCustomer.name);
                            Console.WriteLine("Rendelesek szama: " + activeCustomer.orderCount);

                            Console.WriteLine("=========================================");
                        }
                        else if (reportChoice == 0)
                        {
                            break;
                        }
                    }
                }
                else if (menuChoice == 0)
                {
                    break;
                }
            }
        }
    }
}
