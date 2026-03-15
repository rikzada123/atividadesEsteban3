using System;

 class Program
{
    static void Main()
    {
        int i, n, x;

        Console.Write("Digite um valor N: ");
        n = int.Parse(Console.ReadLine());

        for (i = 1; i <= n; i++)
        {
            Console.Write("Digite um valor: ");
            x = int.Parse(Console.ReadLine());

            if (x == 0)
            {
                Console.WriteLine("NULL");
            }
            else
            {
                if (x % 2 == 0)
                {
                    Console.Write("EVEN ");
                }
                else
                {
                    Console.Write("ODD ");
                }

                if (x > 0)
                {
                    Console.WriteLine("POSITIVE");
                }
                else
                {
                    Console.WriteLine("NEGATIVE");
                }
            }
        }
    }
}