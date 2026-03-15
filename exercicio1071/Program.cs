using System;

class Program
{
    static void Main()
    {
        int x, y, i;
        int soma = 0;


        Console.Write("Digite o valor de X: ");
        x = int.Parse(Console.ReadLine());

        Console.Write("Digite o valor de Y: ");
        y = int.Parse(Console.ReadLine());

        for (i = x; i <= y; i++)
        {
            if (i % 2 == 1)
            {
                soma = soma + i;
            }
        }
        System.Console.WriteLine("--------------------------------------------------------------------------");
        System.Console.WriteLine("A soma de todos os numero impares entre "+ x +" e " + y + " é: " +soma);
    }
}