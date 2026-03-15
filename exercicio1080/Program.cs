using System;

class Program
{
    static void Main()
    {
        int i, x;
        int maior = 0;

        for (i = 1; i <= 100; i++)
        {
            Console.Write("Digite um numero: ");
            x = int.Parse(Console.ReadLine());

            if (x > maior)
            {
                maior = x;
                System.Console.WriteLine("Atualmente o numero " + maior + " é o maior");
            }
            else
            {
                System.Console.WriteLine("Atualmente o numero " + maior + " é o maior");   
            }
        }
    }
}