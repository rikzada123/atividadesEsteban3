using System;

class Program
{
    static void Main()
    {
        int n, i;
        int fatorial = 1;

        Console.Write("Digite um valor: ");
        n = int.Parse(Console.ReadLine());

        for(i = 1; i <= n; i++)
        {
            fatorial = fatorial * i;
        }

        System.Console.WriteLine(fatorial);
    }
}