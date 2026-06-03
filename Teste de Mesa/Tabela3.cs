using System;

class Tabela3
{
    static void Main()
    {
        int a = 7;
        int b = a - 6;

        int[] v = new int[10];

        while (b < a)
        {
            v[b] = b + a;
            Console.WriteLine(v[b]);
            b = b + 2;
        }
    }
}