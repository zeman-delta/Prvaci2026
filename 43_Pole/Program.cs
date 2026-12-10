using System.Globalization;

namespace _43_Pole;

class Program
{
    static void Main(string[] args)
    {
        int[] pole1 = new int[10];

        for (int i = 0; i < 10; i++)
        {
            Console.WriteLine(pole1[i]);
        }

        int[] pole2 = new int[125];

        for (int i = 0; i < pole2.Length; i++)
        {
            pole2[i] = i + 1;
        }
        
        for (int i = 0; i < pole2.Length; i++)
        {
            Console.WriteLine(pole2[i]);
        }
        
        // --------
        Console.WriteLine("--------------------------------------------");

        int[] pole3 = new int[20];
        Random rnd = new Random();
        int soucet = 0;
        
        for (int i = 0; i < pole3.Length; i++)
        {
            pole3[i] = rnd.Next(0, 100);

            Console.WriteLine(pole3[i]);

            soucet += pole3[i];
        }

        Console.WriteLine(soucet);

        Console.WriteLine($"průměr: {(double) soucet / pole3.Length}");

        Console.WriteLine("-------- vypiš pozpátku --------");

        Console.WriteLine(pole3[19]);
        Console.WriteLine(pole3[18]);
    }
}