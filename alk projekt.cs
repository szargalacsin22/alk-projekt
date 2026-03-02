using System;
using System.IO;

class Program
{
    static void Main()
    {
        string[] sorok = File.ReadAllLines("ropladba.txt");

        int csapatokSzama = sorok.Length - 1;

        string legregebbiNev = "";
        int legregebbiEv = int.MaxValue;

        int maxNyeres = 0;

        int osszJatekos = 0;

        Console.WriteLine("2010 után alapult csapatok:");

        for (int i = 1; i < sorok.Length; i++)
        {
            string[] adatok = sorok[i].Split('|');

            string nev = adatok[0].Trim();
            int jatekos = int.Parse(adatok[1]);
            int nyeres = int.Parse(adatok[2]);
            string helyszin = adatok[3].Trim();
            int alapitas = int.Parse(adatok[4]);
            string edzo = adatok[5].Trim();

            if (alapitas < legregebbiEv)
            {
                legregebbiEv = alapitas;
                legregebbiNev = nev;
            }

            if (nyeres > maxNyeres)
            {
                maxNyeres = nyeres;
            }
            osszJatekos += jatekos;

            if (alapitas > 2010)
            {
                Console.WriteLine(nev);
            }
        }

        Console.WriteLine("Legkorábban alapult csapat:");
        Console.WriteLine(legregebbiNev + " - " + legregebbiEv);

        Console.WriteLine("Legtöbb nyerés száma:");
        Console.WriteLine(maxNyeres);

        Console.WriteLine("Csapatok száma:");
        Console.WriteLine(csapatokSzama);

        double atlag = (double)osszJatekos / csapatokSzama;
        Console.WriteLine("Átlagos játékosszám:");
        Console.WriteLine(atlag);

        Console.WriteLine("\nLegtöbb nyeréssel rendelkező csapat(ok):");

        for (int i = 1; i < sorok.Length; i++)
        {
            string[] adatok = sorok[i].Split('|');
            string nev = adatok[0].Trim();
            int nyeres = int.Parse(adatok[2]);

            if (nyeres == maxNyeres)
            {
                Console.WriteLine(nev);
            }
        }
    }
}
