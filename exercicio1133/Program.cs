using System;

class Program
{
    static void Main()
    {
        int i, x, y;
        
        Console.Write("Digite o valor de X: ");
        x = int.Parse(Console.ReadLine());

        Console.Write("Digite o valor de Y: ");
        y = int.Parse(Console.ReadLine());

        for(i = x; i < y; i++)
        {
            if(i % 5 == 2 || i % 5 == 3)
            {
                System.Console.WriteLine(i);
            }
        }
    }
}