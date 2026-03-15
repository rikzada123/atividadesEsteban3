using System;

class Program
{
    static void Main()
    {
        int n;

        System.Console.Write("Digite o valor de N: ");
        n = int.Parse(Console.ReadLine());

        for (int i = 1; i <= n; i++)
        {
            int quadrado = i * i;
            int cubo = i * i * i;

            Console.WriteLine(i + " " + quadrado + " " + cubo);
            Console.WriteLine(i + " " + (quadrado + 1) + " " + (cubo + 1));
        }
    }
}