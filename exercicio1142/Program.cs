using System;

class Program
{
    static void Main()
    {
        int n, i;
        int contador = 1;

        Console.Write("Digite o valor de N: ");     
        n = int.Parse(Console.ReadLine());

        for( i = 1; i <= n; i++)
        {
            Console.WriteLine(contador + " " + (contador+1) + " " + (contador+2) + " PUM");
            contador += 4;
        }
    }
}