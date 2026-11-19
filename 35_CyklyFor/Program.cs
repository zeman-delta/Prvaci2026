using System.Globalization;

namespace _35_CyklyFor;

class Program
{
    static void Main(string[] args)
    {
        
        for (int i = 1; i < 5; i++)
        {
            Console.WriteLine($"{i}: HW!");
        }

        for (int i = 0; i < 100; i++)
        {
            Console.WriteLine(i + 1);
        }

        for (int i = 1; i <= 100; i++)
        {
            Console.WriteLine(i);
        }

        for (int i = 0; i <= 100; i++)
        {
            if (i % 5 == 0)
            {
                Console.WriteLine(i);
            }
        }

        for (int i = 0; i <= 100; i += 5)
        {
            Console.WriteLine(i);
        }




        int a = 1200;
        for (int i = 0; i <= a; i += 5)
        {
            if (i == a)
            {
                Console.Write($"{i}");
            }
            else
            {
                Console.Write($"{i}, ");
            }


            if (i % 100 == 0)
            {
                Console.WriteLine();
            }
        }

        Console.WriteLine("------------------------------------------------------");
        
        for (int i = 100; i >= 0; i--)
        {
            if (i == 0)
            {
                Console.Write($"{i}");
            }
            else
            {
                Console.Write($"{i}, ");
            }
        }
        
        Console.WriteLine("------------------------------------------------------");

        int delka = 10;

        for (int i = 0; i < delka; i++)
        {
            Console.Write("-");
        }

        Console.WriteLine();
        
        for (int i = 0; i < delka; i++)
        {
            if (i == delka - 1)
            {
                Console.Write(">");
            }
            else
            {
                Console.Write("-");
            }
        }

        Console.WriteLine();
        
        for (int i = 0; i < delka; i++)
        {
            if (i == 0)
            {
                Console.Write("<");
            }
            else if (i == delka - 1)
            {
                Console.Write(">");
            }
            else
            {
                Console.Write("-");
            }
        }
    }
}