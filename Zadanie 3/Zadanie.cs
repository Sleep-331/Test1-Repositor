using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // ==========================================
        // ETAP 1 – Mapa gry (tablica 2D string[,])
        // ==========================================
        string[,] mapa =
        {
            { "P", ".", "." },
            { ".", "X", "." },
            { ".", ".", "X" }
        };

        Console.WriteLine("=== MAPA GRY ===");
        int liczbaWierszy = mapa.GetLength(0);
        int liczbaKolumn = mapa.GetLength(1);

        for (int wiersz = 0; wiersz < liczbaWierszy; wiersz++)
        {
            for (int kolumna = 0; kolumna < liczbaKolumn; kolumna++)
            {
                Console.Write(mapa[wiersz, kolumna]);
                if (kolumna < liczbaKolumn - 1)
                {
                    Console.Write(" ");
                }
            }
            Console.WriteLine();
        }

        // ==========================================
        // ETAP 2 – Drużyna bohaterów (List<string>)
        // ==========================================
        List<string> druzyna = new List<string>
        {
            "Wojownik",
            "Mag",
            "Łucznik"
        };

        Console.WriteLine("\n=== DRUŻYNA ===");
        foreach (string bohater in druzyna)
        {
            Console.WriteLine(bohater);
        }

        Console.WriteLine();
        druzyna.Add("Paladyn");
        Console.WriteLine("Dodano: Paladyn");

        druzyna.Remove("Mag");
        Console.WriteLine("Usunięto: Mag");

        Console.WriteLine("\nAktualna drużyna:");
        foreach (string bohater in druzyna)
        {
            Console.WriteLine(bohater);
        }

        Console.WriteLine($"\nLiczba postaci: {druzyna.Count}");

        // ==========================================
        // ETAP 3 – Poziomy bohaterów (Dictionary<string, int>)
        // ==========================================
        Dictionary<string, int> poziomy = new Dictionary<string, int>
        {
            { "Wojownik", 5 },
            { "Łucznik", 3 },
            { "Paladyn", 1 }
        };

        // Zwiększenie poziomu Wojownika o 1
        poziomy["Wojownik"]++;

        Console.WriteLine("\n=== POZIOMY POSTACI ===");
        foreach (KeyValuePair<string, int> wpis in poziomy)
        {
            Console.WriteLine($"{wpis.Key}: poziom {wpis.Value}");
        }

        bool czyMagIstnieje = poziomy.ContainsKey("Mag");
        string odpowiedzMag = czyMagIstnieje ? "Tak" : "Nie";
        Console.WriteLine($"\nCzy Mag istnieje w słowniku? {odpowiedzMag}");
    }
}