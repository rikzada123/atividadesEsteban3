using System;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

class Program
{
    static void Main()
    {
        int y, x, i;
        int soma = 0;
        
        Console.Write("Digite o valor de X: ");
        x = int.Parse(Console.ReadLine());

        Console.Write("Digite o valor de Y: ");
        y = int.Parse(Console.ReadLine());

        for(i = x; i <= y; i++)
        {
            if(i % 13 != 0)
            {
                soma += i;
            }
        }
        System.Console.WriteLine(soma);
    }
}