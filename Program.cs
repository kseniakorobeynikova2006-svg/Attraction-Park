using System;

namespace AmusementPark
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ПАРК АТТРАКЦИОНОВ 'РАДОСТЬ' ===\n");
            
            ParkMenu menu = new ParkMenu();
            menu.ShowMainMenu();
            
            Console.WriteLine("\nСпасибо за посещение! Ждем вас снова!");
            Console.ReadKey();
        }
    }
}