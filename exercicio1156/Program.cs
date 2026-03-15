using System;

class Program
{
    static void Main()
    {
        double S = 0;
        double numerador = 1;
        double denominador = 1;

        while (numerador <= 39)
        {
            S += numerador / denominador;

            numerador += 2;
            denominador *= 2;
        }

        Console.WriteLine(S.ToString("F2"));
    }
}