using System;

class Program
{
    static void Main()
    {
        int jInicio = 7;

        for (int i = 1; i <= 9; i += 2)
        {
            for (int j = jInicio; j >= jInicio - 2; j--)
            {
                Console.WriteLine("I=" + i + " J=" + j);
            }

            jInicio += 2;
        }
    }
}