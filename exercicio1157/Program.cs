using System;

class Program
{
    static void Main()
    {
        int i, n;

        Console.Write("Digite um valor N: ");
        n = int.Parse(Console.ReadLine());

        for( i = 1; i <= n; i++)
        {
            if(n % i == 0)
            {
                System.Console.WriteLine(i);
            }
        }
    }
}