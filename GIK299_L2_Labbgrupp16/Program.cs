using System;

namespace GIK299_L2_Labbgrupp16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] data = { 13, 14, 15, 17, 15, 16, 14, 18, 19, 17,
                            15, 16, 20, 1, 21, 17, 18, 15, 14, 16,
                       17, 20, 15, 18, 17, 19, 33, 14, 16, 18, 20};
            Temperaturanalys maj = new Temperaturanalys(data);
            while (true)
            {
                Console.WriteLine("\n=== Disas temperaturanalys ===");
                Console.WriteLine("1 Alla dagar | 2 Medel | 3 Varmast");
                Console.WriteLine("4 Kallast | 5 Median | 6 Sortera");
                Console.WriteLine("7 Filtera | 8 Daguppslag | 9 Typvärde");
                Console.WriteLine("10 IQR | 0 Avsluta ");
                Console.WriteLine("Valj: ");
                string val = Console.ReadLine();
                if (val == null)
                {
                    return;
                }
                switch (val.Trim())
                {
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Ogiltigt menyval");
                        break;
                }
            }
        }
        static void Visa (Temperaturanalys maj, int[] dagar)
        {
            if (dagar.Length == 0)
            {
                Console.WriteLine("Inga dagar matchar.");
            }
            foreach (int dag in dagar)
            {
                Console.WriteLine($"{dag} maj: {maj.Temperatur(dag)} °C");
            }
        }


    }
}
