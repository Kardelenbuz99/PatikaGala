using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> davetliler = new List<string>()
        {
            "Bülent Ersoy",
            "Ajda Pekkan",
            "Ebru Gündeş",
            "Hadise",
            "Hande Yener",
            "Tarkan",
            "Funda Arar",
            "Demet Akalın"
        };

        Console.WriteLine("** Davetliler **\n");

        // for döngüsü ile yazdırma
        for (int i = 0; i < davetliler.Count; i++)
        {
            Console.ForegroundColor = ConsoleColor.Red; // numaralar kırmızı
            Console.Write($"{i + 1} - ");
            Console.ResetColor(); // isimler normal renk
            Console.WriteLine(davetliler[i]);
        }

        // veya foreach ile
        /*
        int sira = 1;
        foreach (var isim in davetliler)
        {
            Console.WriteLine($"{sira} - {isim}");
            sira++;
        }
        */
    }
}
