using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        CultureInfo.CurrentCulture = new CultureInfo("pl-PL");

        string[] postacie =
        {
            "Oleh;160;22;25",
            "Nino;90;42;8",
            "Borin;120;28;15",
            "Bread;145;29;22",
            "Miku;95;38;9",
            "Rem;115;25;17",
            "Ragnar;170;33;27",
            "Nyx;85;45;7"
        };

        int liczbaTankow = 0;
        int liczbaZabojcow = 0;
        int liczbaZrownowazonych = 0;

        string najlepszyAtkNazwa = "";
        int najlepszyAtkWartosc = -1;

        int sumaHp = 0;

        Console.WriteLine("========== ANALIZA POSTACI ==========\n");

        foreach (string wpis in postacie)
        {
            string[] elementy = wpis.Split(';');

            string nazwa = elementy[0];
            int hp = int.Parse(elementy[1]);
            int atk = int.Parse(elementy[2]);
            int def = int.Parse(elementy[3]);

            string rola;
            if (hp >= 140 && def >= 20)
            {
                rola = "Tank";
                liczbaTankow++;
            }
            else if (atk >= 35)
            {
                rola = "Zabójca";
                liczbaZabojcow++;
            }
            else
            {
                rola = "Zrównoważony";
                liczbaZrownowazonych++;
            }

            if (atk > najlepszyAtkWartosc)
            {
                najlepszyAtkWartosc = atk;
                najlepszyAtkNazwa = nazwa;
            }

            sumaHp += hp;

            Console.WriteLine($"Postać: {nazwa}");
            Console.WriteLine($"HP: {hp} | ATK: {atk} | DEF: {def}");
            Console.WriteLine($"Rola: {rola}\n");
        }

        Console.WriteLine("========== LISTA POSTACI ==========");
        for (int i = 0; i < postacie.Length; i++)
        {
            string[] elementy = postacie[i].Split(';');
            Console.WriteLine($"{i + 1}. {elementy[0]}");
        }

        int liczbaPostaci = postacie.Length;
        double srednieHp = liczbaPostaci > 0 ? (double)sumaHp / liczbaPostaci : 0;

        Console.WriteLine("\n========== PODSUMOWANIE ==========");
        Console.WriteLine($"Liczba postaci: {liczbaPostaci}");
        Console.WriteLine($"Tankowie: {liczbaTankow}");
        Console.WriteLine($"Zabójcy: {liczbaZabojcow}");
        Console.WriteLine($"Zrównoważeni: {liczbaZrownowazonych}");
        Console.WriteLine($"Największy atak: {najlepszyAtkNazwa} ({najlepszyAtkWartosc} ATK)");
        Console.WriteLine($"Średnia liczba HP: {srednieHp}");
    }
}