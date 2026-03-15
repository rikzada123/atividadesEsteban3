using System;

class Program
{
    static void Main()
    {
        int n;
        double a, b, c, media;

        Console.Write("Digite a quantidade de casos: ");
        n = int.Parse(Console.ReadLine());

        for (int i = 1; i <= n; i++)
        {
            // aqui eu fiz que eu posso usar a mesma linha para digitar as 3 notas, aprendi em um curso da UDEMY8

            Console.Write("Digite tres numeros: ");
            string[] valores = Console.ReadLine().Split(' ');

            a = double.Parse(valores[0]);
            b = double.Parse(valores[1]);
            c = double.Parse(valores[2]);

            media = (a * 2 + b * 3 + c * 5) / 10;

            Console.WriteLine("Media: " + media.ToStrin("F1"));
        }
    }
}