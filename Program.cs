using System;
using System.Linq;

class Program2

{
    static void Main()
    {
        int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        
        var result = numbers.Skip(3);
        
        Console.WriteLine("Результат:");
        Console.WriteLine(string.Join(", ", result));
    }
}