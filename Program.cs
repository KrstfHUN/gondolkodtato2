using System;
using System.Collections.Generic;

namespace EletkorTalalda
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Életkor találós játék ===\n");
            Console.WriteLine("Feladat:");
            Console.WriteLine("A bátyám kétjegyű életkorában ha a számjegyeket négyzetre emelem");
            Console.WriteLine("és összeadom, akkor pontosan 45-öt kapok.");
            Console.WriteLine("\nHány éves lehet a bátyám?\n");
            Console.WriteLine("3 próbálkozásod van!\n");

            // Először kiszámoljuk az összes helyes megoldást
            List<int> helyesMegoldasok = new List<int>();

            for (int kor = 10; kor < 100; kor++)
            {
                int a = kor / 10;
                int b = kor % 10;

                int negyzetekOsszege = a * a + b * b;

                if (negyzetekOsszege == 45)
                {
                    helyesMegoldasok.Add(kor);
                }
            }

            // Játék logika
            int probalkozasok = 3;
            bool talalt = false;

            for (int i = 1; i <= probalkozasok; i++)
            {
                Console.Write($"{i}. próbálkozás: ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out int tipp))
                {
                    if (helyesMegoldasok.Contains(tipp))
                    {
                        Console.WriteLine($"\n🎉 GRATULÁLOK! Eltaláltad! A bátyád {tipp} éves!");
                        talalt = true;

                        // Ellenőrzés mutatása
                        int a = tipp / 10;
                        int b = tipp % 10;
                        Console.WriteLine($"\nEllenőrzés:");
                        Console.WriteLine($"  Számjegyek: {a} és {b}");
                        Console.WriteLine($"  {a}² + {b}² = {a * a} + {b * b} = {a * a + b * b} ✓");

                        if (helyesMegoldasok.Count > 1)
                        {
                            Console.Write($"\nEgyébként még ");
                            List<int> tobbiek = new List<int>(helyesMegoldasok);
                            tobbiek.Remove(tipp);
                            Console.Write($"{string.Join(" és ", tobbiek)} is jó megoldás");
                            Console.WriteLine(tobbiek.Count > 1 ? "ok lennének." : " lenne.");
                        }
                        break;
                    }
                    else
                    {
                        Console.WriteLine("❌ Sajnos nem jó.");

                        if (i < probalkozasok)
                        {
                            Console.WriteLine($"Még {probalkozasok - i} próbálkozásod van.\n");
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Kérlek, egy számot adj meg!");
                    i--; // Ez a próbálkozás nem számít
                }
            }

            if (!talalt)
            {
                Console.WriteLine($"\n😔 Sajnos elfogytak a próbálkozásaid.");

                if (helyesMegoldasok.Count == 1)
                {
                    Console.WriteLine($"A helyes válasz: {helyesMegoldasok[0]} év volt.\n");
                }
                else
                {
                    Console.WriteLine($"A helyes válaszok: {string.Join(" vagy ", helyesMegoldasok)} év.\n");
                }

                // Magyarázat minden megoldáshoz
                Console.WriteLine("Megoldás(ok):");
                foreach (int megoldas in helyesMegoldasok)
                {
                    int a = megoldas / 10;
                    int b = megoldas % 10;
                    Console.WriteLine($"  {megoldas}: {a}² + {b}² = {a * a} + {b * b} = {a * a + b * b} ✓");
                }
            }

            Console.WriteLine("\nNyomj meg egy billentyűt a kilépéshez...");
            Console.ReadKey();
        }
    }
}