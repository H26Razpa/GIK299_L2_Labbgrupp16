using System;

namespace GIK299_L2_Labbgrupp16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Temperaturdata för maj, en per dag (index 0 = 1 maj).
            // Fasta värden i stället för slumpade, så att vi kan kontrollera
            // att medel, median, max och min räknas rätt.
            int[] data =
            {
                13, 14, 15, 17, 15, 16, 14, 18, 19, 17,
                15, 16, 20, 1, 21, 17, 18, 15, 14, 16,
                17, 20, 15, 18, 17, 19, 33, 14, 16, 18, 20
            };

            // Skapar ett objekt av vår klass. Alla analyser görs via maj.
            Temperaturanalys maj = new Temperaturanalys(data);

            while (true)
            {
                Console.WriteLine("\n=== Disas temperaturanalys ===");
                Console.WriteLine("1 Alla dagar | 2 Medel | 3 Varmast");
                Console.WriteLine("4 Kallast | 5 Median | 6 Sortera");
                Console.WriteLine("7 Filtrera | 8 Daguppslag | 9 Typvärde");
                Console.WriteLine("0 Avsluta ");
                Console.Write("Välj: ");

                string val = Console.ReadLine();
                if (val == null)
                {
                    return;
                }

                switch (val.Trim())
                {
                    case "0":
                        return;

                    // User story 1: alla dagar med temperatur.
                    case "1":
                        Visa(maj, maj.AllaDagar());
                        break;

                    // User story 2: medeltemperatur.
                    case "2":
                        Console.WriteLine($"Medeltemperatur i maj: {maj.Medel():F1} °C");
                        break;

                    // User story 3: varmaste dag(ar).
                    case "3":
                        Console.WriteLine("Varmaste dag(ar):");
                        Visa(maj, maj.Extremdagar(true));
                        break;

                    // User story 4: kallaste dag(ar).
                    case "4":
                        Console.WriteLine("Kallaste dag(ar):");
                        Visa(maj, maj.Extremdagar(false));
                        break;

                    // User story 5: mediantemperatur.
                    case "5":
                        Console.WriteLine($"Mediantemperatur i maj: {maj.Median():F1} °C");
                        break;

                    // User story 6: sortering. Klassen sorterar en kopia,
                    // så originalordningen (val 1 och 8) påverkas inte.
                    case "6":
                        Console.Write("Stigande (s) eller fallande (f)? ");
                        string riktning = Console.ReadLine();
                        bool stigande = riktning == null || riktning.Trim().ToLower() != "f";
                        Visa(maj, maj.SorteraDagar(stigande));
                        break;

                    // User story 7: dagar över ett tröskelvärde.
                    case "7":
                        double gräns = LäsDecimaltal("Visa dagar varmare än (°C): ");
                        Visa(maj, maj.DagarÖver(gräns));
                        break;

                    // User story 8: dagen före och efter.
                    case "8":
                        int dag = LäsDag(maj);
                        var uppslag = maj.Daguppslag(dag);

                        // Saknas dag före/efter skriver vi det i stället för en temperatur.
                        string före = uppslag.Före.HasValue ? $"{uppslag.Före} °C" : "finns ingen (före 1 maj)";
                        string efter = uppslag.Efter.HasValue ? $"{uppslag.Efter} °C" : "finns ingen (efter 31 maj)";

                        Console.WriteLine($"Dagen före:  {före}");
                        Console.WriteLine($"{dag} maj:     {uppslag.Idag} °C");
                        Console.WriteLine($"Dagen efter: {efter}");
                        break;

                    // User story 9: vanligast förekommande temperatur(er).
                    case "9":
                        var typ = maj.Typvärden();
                        if (typ.Värden.Length == 0)
                        {
                            Console.WriteLine("Ingen temperatur förekommer mer än en gång.");
                        }
                        else
                        {
                            Console.WriteLine($"Vanligaste temperatur(er), {typ.Frekvens} gånger var:");
                            foreach (int t in typ.Värden)
                            {
                                Console.WriteLine($"  {t} °C");
                            }
                        }
                        break;

                    default:
                        Console.WriteLine("Ogiltigt menyval");
                        break;
                }
            }
        }

                    default:
                        Console.WriteLine("Ogiltigt menyval");
                        break;
                }
            }
        }

        // Hjälpmetod som skriver ut en lista med dagar och deras temperatur.
        static void Visa(Temperaturanalys maj, int[] dagar)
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

        // Frågar tills användaren skriver ett giltigt tal (TryParse i stället för try-catch).
        static double LäsDecimaltal(string fråga)
        {
            while (true)
            {
                Console.Write(fråga);
                string text = Console.ReadLine();
                if (double.TryParse(text, out double tal))
                {
                    return tal;
                }
                Console.WriteLine("Skriv ett tal, t.ex. 18 eller 17,5.");
            }
        }

        // Frågar tills användaren skriver en dag mellan 1 och 31 (int.TryParse + intervallkontroll).
        static int LäsDag(Temperaturanalys maj)
        {
            while (true)
            {
                Console.Write("Vilken dag i maj (1–31)? ");
                string text = Console.ReadLine();
                if (int.TryParse(text, out int dag) && maj.ÄrGiltigDag(dag))
                {
                    return dag;
                }
                Console.WriteLine("Ogiltig dag. Skriv ett heltal mellan 1 och 31.");
            }
        }
    }
}