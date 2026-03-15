using System;

class Program
{
    static void Main()
    {

        int n, i;
        double quadrado;

        Console.Write("Digite um valor N: ");
        n = int.Parse(Console.ReadLine());

        for (i = 1; i <= n; i++)
        {
            if(i % 2 == 0)
            {
                quadrado = Math.Pow(i, 2);
                System.Console.WriteLine("O numero "+ i + " ^2 é: " +quadrado);
            }
        }
    }
}