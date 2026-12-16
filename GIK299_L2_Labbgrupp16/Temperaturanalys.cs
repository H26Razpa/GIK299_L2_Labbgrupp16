using System;

namespace GIK299_L2_Labbgrupp16;

public class Temperaturanalys
{
    // Maj har 31 dagar och temperaturerna lagras i en privat array.
    public const int AntalDagar = 31;
    public int[] Grader { get; }

    //konstruktor som validerar och kopierar temperaturdatan.
    public Temperaturanalys(int[] data)
    {
        if (data.Length != AntalDagar)
            throw new ArgumentException("Maj har 31 dagar!");
        Grader = (int[])data.Clone();
    }
    
    //hämtar temperaturen för en specifik dag.
    public int Temperatur(int dag)
    {
        return Grader[dag - 1]; // Arrayindex börjar på 0.
    }
    
    //Gemensam hjälpmetod som hittar dagar utifrån ett villkor.
    //func<int, bool> tar emot ett heltal och returnerar true eller false.
    private int[] Matcha(Func<int, bool> villkor)
    {
        int[] dagar = new int[AntalDagar];
        int antal = 0;

        for (int i = 0; i < Grader.Length; i++)
        {
            if (villkor(Grader[i]))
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
}