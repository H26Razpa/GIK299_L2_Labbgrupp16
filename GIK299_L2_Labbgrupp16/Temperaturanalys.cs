using System;
using System.Collections;

namespace GIK299_L2_Labbgrupp16;

public class Temperaturanalys
{
    // Maj har 31 dagar och temperaturerna lagras i en privat array.
    public const int AntalDagar = 31;
    public int[] grader;

    //konstruktor som validerar och kopierar temperaturdatan.
    public Temperaturanalys(int[] data)
    {
        if (data.Length != AntalDagar)
            throw new ArgumentException("Maj har 31 dagar!");
        grader = (int[])data.Clone();
    }

    //hämtar temperaturen för en specifik dag.
    public int Temperatur(int dag)
    {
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
    public int[] AllaDagar()
    {
        return Matcha(_ => true);
    }

    // 2. Beräknar medeltemperaturen. 
    public double Medel()
    {
        double summa = 0;

        foreach (int t in grader)
            summa += t;

        return summa / grader.Length;
    }

    // 3–4. Hittar varmaste eller kallaste dagar.
    // true = varmast, false = kallast.
    public int[] Extremdagar(bool varmast)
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
}