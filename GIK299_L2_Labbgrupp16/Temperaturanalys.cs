using System;

namespace GIK299_L2_Labbgrupp16;

public class Temperaturanalys
{
    // Maj har 31 dagar och temperaturerna lagras i en privat array.
    public const int AntalDagar = 31;
    private readonly int[] grader;

    //konstruktor som validerar och kopierar temperaturdatan.
    public Temperaturanalys(int[] data)
    {
        if (data.Length != AntalDagar)
            throw new ArgumentException("Maj har 31 dagar!");
        grader = (int[])data.Clone();
    }

    // Hämtar temperaturen för en specifik dag (1–31).
    // Klassen kontrollerar själv dagen så att den inte kan krascha med fel index.
    public int HämtaTemperatur(int dag)
    {
        if (!ÄrGiltigDag(dag))
            throw new ArgumentOutOfRangeException(nameof(dag), "Dagen måste vara 1–31.");

        return grader[dag - 1]; // Arrayindex börjar på 0.
    }

    //Gemensam hjälpmetod som hittar dagar utifrån ett villkor.
    //func<int, bool> tar emot ett heltal och returnerar true eller false.
    private int[] Matcha(Func<int, bool> villkor)
    {
        int[] dagar = new int[AntalDagar];
        int antal = 0;

        for (int i = 0; i < grader.Length; i++)
        {
            if (villkor(grader[i]))
                dagar[antal++] = i + 1;
        }

        // Anpassar arrayens storlek till antalet träffar.
        Array.Resize(ref dagar, antal);
        return dagar;
    }


    // 1. Returnerar samtliga dagnummer.
    public int[] HämtaAllaDagar()
    {
        return Matcha(_ => true);
    }

    // 2. Beräknar medeltemperaturen. 
    public double BeräknaMedel()
    {
        double summa = 0;

        foreach (int t in grader)
            summa += t;

        return summa / grader.Length;
    }

    // 3–4. Hittar varmaste eller kallaste dagar.
    // true = varmast, false = kallast.
    public int[] HittaExtremdagar(bool varmast)
    {
        int extrem = grader[0];

        foreach (int t in grader)
        {
            if (varmast ? t > extrem : t < extrem)
                extrem = t;
        }

        // Returnerar alla dagar med samma extremvärde.
        return Matcha(t => t == extrem);
    }

    // Sorterar en kopia för att behålla originalets datumordning.
    private int[] SorteraGrader()
    {
        int[] kopia = (int[])grader.Clone();
        Array.Sort(kopia);
        return kopia;
    }

    // 5. Beräknar medianen av temperaturerna.
    public double BeräknaMedian()
    {
        return BeräknaMedianAv(SorteraGrader());
    }

    // Hjälpmetod som hanterar både jämnt och udda antal värden.
    private static double BeräknaMedianAv(int[] sorterat)
    {
        int mitten = sorterat.Length / 2;

        // Udda antal: mittvärdet. Jämnt antal: medelvärdet av de två mittersta.
        return sorterat.Length % 2 == 1
            ? sorterat[mitten]
            : ((double)sorterat[mitten - 1] + sorterat[mitten]) / 2;
    }

    // 6. sortera dagarna efter stigande eller fallande temperatur.
    // Sortera kopior, så originalarrayen inte påverkas
    public int[] SorteraDagar(bool stigande)
    {
        int[] kopia = (int[])grader.Clone();
        int[] dagar = HämtaAllaDagar();

        // Sorterar temp och dagnummer
        Array.Sort(kopia, dagar);
        if (!stigande)
            Array.Reverse(dagar);
        return dagar;
    }
    
    // 7. Returnerar dagar med temperatur över angiven gräns.
    public int[] FiltreraDagarÖver(double gräns)
    {
        return Matcha(t => t > gräns);
    }

    //kontrollera dagnummer finns i maj 1-31
    public bool ÄrGiltigDag(int dag)
    {
        return dag >= 1 && dag <= AntalDagar;
    }
    // 8. Hämtar temperaturen för en dag samt dagen före och efter.
    // int? = "ett heltal eller inget värde": 1 maj har ingen dag före
    // och 31 maj ingen dag efter, så då returneras null i stället för att krascha.
    public (int? Före, int Idag, int? Efter) SlåUppDag(int dag)
    {
        int? före = dag > 1 ? HämtaTemperatur(dag - 1) : null;
        int? efter = dag < AntalDagar ? HämtaTemperatur(dag + 1) : null;
        return (före, HämtaTemperatur(dag), efter);
    }
        
    // 9. Returnerar de vanligaste temperaturerna och hur många gånger de förekommer.
    // Sorterar en kopia så att lika värden hamnar bredvid varandra, och räknar sedan
    // hur långa "grupperna" av samma temperatur är.
    public (int[] Värden, int Frekvens) HittaTypvärden()
    {
        int[] sorterat = SorteraGrader();
        int[] vanligaste = new int[AntalDagar];

        int flest = 1;
        int antal = 0;

        for (int i = 0; i < sorterat.Length;)
        {
            int start = i;
            int värde = sorterat[i];

            // Räknar hur många gånger samma temperatur förekommer i rad.
            while (i < sorterat.Length && sorterat[i] == värde)
                i++;

            int frekvens = i - start;

            // Ny högsta frekvens: nollställ tidigare träffar.
            if (frekvens > flest)
            {
                flest = frekvens;
                antal = 0;
            }

            // Sparar alla temperaturer som delar den högsta frekvensen.
            if (frekvens == flest && flest > 1)
                vanligaste[antal++] = värde;
        }

        Array.Resize(ref vanligaste, antal);
        return (vanligaste, flest);
    }
}