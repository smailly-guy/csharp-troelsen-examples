using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        int[] numbers = { 10, 20, 30, 40, 1, 2, 3, 8 };

       
        var subset = from n in numbers
                     where n < 10
                     select n;

        Console.WriteLine("Числа менші за 10:");
        foreach (var i in subset)
            Console.WriteLine(i);
    }
}
