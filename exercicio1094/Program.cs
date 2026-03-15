using System;
class Program
{
    static void Main()
    {
        int i,n, C, R, S;
        int coelho = 0;
        int sapo = 0;
        int rato = 0;
        int total = 0;

        Console.Write("Digite um valor N: ");
        n = int.Parse(Console.ReadLine());
        Console.WriteLine("TIPOS DE COBAIA:");
        Console.WriteLine("COELHO = C");
        Console.WriteLine("RATO = R");
        Console.WriteLine("SAPO = S");

        for (i = 1; i <= n; i++)
        {
            Console.Write("Digite a quantidade e o tipo de cobaia: ");
            string[] entrada = Console.ReadLine(). Split(' ');

            int quantidade = int.Parse(entrada[0]);
            char animal = char.Parse(entrada[1]);

            total += quantidade;

            if(animal == 'C')
            {
                coelho += quantidade;
            }

            else if(animal == 'R')
            {
                rato += quantidade;
            }

            else if (animal == 'S')
            {
                sapo += quantidade;
            }

        }
            double pCoelho = (double)coelho / total * 100;
            double pRato = (double)rato / total * 100;
            double pSapo = (double)sapo / total * 100;

            System.Console.WriteLine("-----------------------------------------------");
            System.Console.WriteLine("A quantidade total de cobais é: " + total);
            System.Console.WriteLine("A quantidade de coelhos foram: " + coelho);
            System.Console.WriteLine("A quantidade de ratos foram: " + rato);
            System.Console.WriteLine("A quantidade de sapos foram: " + sapo);
            System.Console.WriteLine("------------------------------------------------");
            System.Console.WriteLine("Porcentual de Coelhos: " + pCoelho.ToString("F2") + "%");
            System.Console.WriteLine("Porcentual de Coelhos: " + pRato.ToString("F2") +"%");
            System.Console.WriteLine("Porcentual de Coelhos: " + pSapo.ToString("F2") + "%");
    }
}