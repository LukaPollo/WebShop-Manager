using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using WebShop.DTO;

namespace WebShop.Logic
{
    public class DatabaseService
    {
        public static bool DatabaseServiceFun(string dbPath)
        {
            List<OrderItem> listOrderItems = CsvReader.ReadOrdersCsv(@"C:\Users\podluk956\Downloads\WebShop-Manager\WebShop.Logic\Data\orders.csv");
            List<Product> listProduct = CsvReader.ReadProductsCsv(@"C:\Users\podluk956\Downloads\WebShop-Manager\WebShop.Logic\Data\products.csv");
            using(MySqlConnection conn = new MySqlConnection(dbPath))
            {
                conn.Open();
                


                return true;
            }
        }
    }
}
