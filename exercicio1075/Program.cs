using System;

class Program
{
    static void Main()
    {
        int i, n;

        Console.Write("Digite um valor: ");
        n = int.Parse(Console.ReadLine());

        for (i = 1; i <=10000; i++)
        {
            if(i % n == 2)
            {
                System.Console.WriteLine("O numero " + i + " tem o resto da divisão de " + n + " igual a 2");
            }
        }
    }
}