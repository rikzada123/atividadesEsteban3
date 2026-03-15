using System;

class Program
{
    static void Main()
    {
        int x, i;
        Console.Write("Digite um numero inteiro: ");
        x = int.Parse(Console.ReadLine());

        for (i = 1; i <= x; i++)
        {
            if(i % 2 == 1)
            {
                System.Console.WriteLine(i);
            }
        }
    }
}