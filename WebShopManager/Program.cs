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

                        //termek szama
                        //kategoriak szama
                        //vasarlok szama
                        //rendelesek szama
                        //rendelesi tetelek szama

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
                            Console.WriteLine("\n\n=========================================\r\n            TERMEKEK ARSTATISZTIKAJA\r\n=========================================\r\n");
                            Console.WriteLine("\nLEGDRAGABB TERMEK\r\n-----------------------------------------");
                            //termek neve
                            //kategoria
                            //ar
                            Console.WriteLine("\nLEGOLCSOBB TERMEK\r\n-----------------------------------------");
                            //termek neve
                            //kategoria
                            //ar
                            Console.WriteLine("\n-----------------------------------------");
                            //atlagos termekar
                            Console.WriteLine("\n-----------------------------------------");

                        }
                        if (UserInputKimutatasok == 2)
                        {
                            Console.WriteLine("=========================================\r\n            RENDELESI STATISZTIKA\r\n=========================================");
                            Console.WriteLine("\nLEGNAGYOBB RENDELES\r\n-----------------------------------------");
                            //rendeles azonosito
                            //vasarlo
                            //datum
                            //vegosszeg

                            Console.WriteLine("\nLEGKISEBB RENDELES\r\n-----------------------------------------");
                            //rendeles azonosito
                            //vasarlo
                            //datum
                            //vegosszeg

                            Console.WriteLine("\n-----------------------------------------");
                            //atlagos rendelesi ertek
                            Console.WriteLine("\n-----------------------------------------");

                        }
                        if (UserInputKimutatasok == 3)
                        {
                            Console.WriteLine("\n\n=========================================\r\n            VASARLOI OSSZESITES\r\n=========================================\r\n");
                            Console.WriteLine("Nev       Telepules       Rendelesek       Osszesen");
                            Console.WriteLine("-------------------------------------------------------------");
                            //adatok .....
                            Console.WriteLine("-------------------------------------------------------------");
                        }
                        if (UserInputKimutatasok == 4)
                        {
                            Console.WriteLine("\n\n=========================================\r\n            TERMEKEK SZURESE\r\n=========================================\r\n");
                            //min ar
                            //max ar

                            Console.WriteLine("Rendezes:");
                            Console.WriteLine("1 - Novekvo ar szerint\r\n2 - Csokkeno ar szerint");
                            Console.Write("Valasztas: ");
                            int UserInputFilter = int.Parse(Console.ReadLine());

                            Console.WriteLine("\n\n=========================================\r\n            TALALATOK\r\n=========================================\r\n");
                            Console.WriteLine("Kod       Termek neve       Kategoria       Ar");
                            Console.WriteLine("------------------------------------------------------");
                            // adatok .....
                            Console.WriteLine("------------------------------------------------------");
                            //talalatok szama
                        }
                        if (UserInputKimutatasok == 5)
                        {
                            Console.WriteLine("\n\n=========================================\r\n            VASARLOI RENDELESEK\r\n=========================================\r\n");
                            Console.WriteLine("Add meg a vasarlo e-mail-cimet:");
                            int UserInputEmail = int.Parse(Console.ReadLine());

                            //adatok

                            Console.WriteLine("---------------------------------------------------------");
                            Console.WriteLine("Rendeles      Datum      Termekek szama      Vegosszeg");
                            Console.WriteLine("---------------------------------------------------------");
                            //adatok
                            Console.WriteLine("---------------------------------------------------------");

                            //rendelesek szama
                            //osszes vasarlas
                            Console.WriteLine("---------------------------------------------------------");

                        }
                        if (UserInputKimutatasok == 6)
                        {
                            Console.WriteLine("\n\n=========================================\r\n            WEBSHOP SZTATISZTIKA\r\n=========================================\r\n");
                            //osszes rendeles
                            //osszes rendelesi tetel
                            //osszes bevetel
                            //atlagos rendelesi ertek

                            Console.WriteLine("---------------------------------------------------------");
                            Console.WriteLine("LEGNEPSZERUBB TERMEK");
                            Console.WriteLine("---------------------------------------------------------");
                            //adat
                            //eladott mennyiseg

                            Console.WriteLine("---------------------------------------------------------");
                            Console.WriteLine("LEGAKTIVABB VASARLO");
                            Console.WriteLine("---------------------------------------------------------");
                            //nev
                            //rendelesek szama

                            Console.WriteLine("=========================================");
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
