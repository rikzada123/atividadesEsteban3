using System;

class Program
{
    static void Main()
    {
        int i, n;
        int dentro = 0;
        int fora = 0;

        Console.Write("Digite um valor N: ");
        n = int.Parse(Console.ReadLine()!);

        for(i = 1; i <= n; i++)
        {
            if(i >=10 && i<=20)
            {
                System.Console.WriteLine("Numero que estão dentro: " +i);
                dentro = dentro +1;
            }
            else
            {
                System.Console.WriteLine("Numeros que estao fora: " +i);
                fora = fora +1;
            }
        }
        System.Console.WriteLine("====================================================================");
        System.Console.WriteLine("Quantidade de numeros que estão dentro de 10 e 20: " + dentro);
        System.Console.WriteLine("Quantidade de numeros que estão fora de 10 e 20: " + fora);
    }
}