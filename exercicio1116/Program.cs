using System;

class Program
{
    static void Main()
    {
        Console.Write("Digite o valor de X: ");
        double x = double.Parse(Console.ReadLine());

        Console.Write("Digite o valor de Y: ");
        double y = double.Parse(Console.ReadLine());

        double divi = x / y;

        if(x < 0 ||  y < 0)
        {
            System.Console.WriteLine("Divisao impossivel");
        }
    
        System.Console.WriteLine("A divisao de " + x + " por " + y + " é igual: " + divi.ToString("F2"));
    }
}