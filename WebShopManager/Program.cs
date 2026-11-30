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
            string dbPath = "server=localhost;port=3307;database=webshop;uid=root";

            while (true)
            {
                Console.WriteLine("\n\n=========================================\r\n            WEBSHOP MANAGER\r\n=========================================");
                Console.WriteLine("1. CSV-adatok importálása\r\n2. Kimutatások\r\n0. Kilépés");
                Console.Write("Válassz műveletet: ");

                int UserInput = int.Parse(Console.ReadLine());
                if (UserInput == 1)
                {
                    Console.WriteLine("========================================\r\n            IMPORT EREDMENY\r\n=========================================\r\n");
                    if (DatabaseService.DatabaseServiceFun(dbPath))
                    {
                        Console.WriteLine("-----------------------------------------\r\nAdatbazisba mentes: SIKERES\r\n-----------------------------------------\r\n");
                        Console.WriteLine("\n\nA feldolgozas befejezodott!");
                        Console.Write("Nyomj ENTER-t a folytatashoz...");
                        Console.ReadLine();
                    }
                }
                if (UserInput == 2)
                {
                    while (true)
                    {
                        Console.WriteLine("\n\n=========================================\r\n            KIMUTATASOK\r\n=========================================\r\n");
                        Console.WriteLine("1. Legdragabb es legolcsobb termek\r\n2. Legnagyobb es legkisebb rendeles\r\n3. Vasarlok osszesitett vasarlasa\r\n4. Termekek rendezese es szurese\r\n5. Rendelesek keresese vasarlo alapjan\r\n6. Rendelesi statisztika\r\n0. Vissza");
                        Console.Write("\nValassz muveletet: ");
                        int UserInputKimutatasok = int.Parse(Console.ReadLine());

                        if (UserInputKimutatasok == 1)
                        {

                        }
                        if (UserInputKimutatasok == 2)
                        {

                        }
                        if (UserInputKimutatasok == 3)
                        {

                        }
                        if (UserInputKimutatasok == 4)
                        {

                        }
                        if (UserInputKimutatasok == 5)
                        {

                        }
                        if (UserInputKimutatasok == 6)
                        {

                        }
                        if (UserInputKimutatasok == 0)
                        {
                            break;
                        }
                    }
                }
                if (UserInput == 0)
                {
                    Environment.Exit(0);
                }
            }
        }
    }
}
