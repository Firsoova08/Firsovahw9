using System;
using MathLibrary;
namespace Firsovahw9
{
    internal class Program
    {
        static void Main(string[] args)
        { //1
            MathTools math = new MathTools();
            int sum = math.Add(5, 3);
            Console.WriteLine($"5 + 3 = {sum}");
            int product = math.Multiply(4, 7);
            Console.WriteLine($"4 * 7 = {product}");
            Console.WriteLine($"10 + 15 = {math.Add(10, 15)}");
            Console.WriteLine($"6 * 8 = {math.Multiply(6, 8)}");
            Console.WriteLine("\nВведите два числа:");
            Console.Write("Первое число: ");
            int num1 = int.Parse(Console.ReadLine());
            Console.Write("Второе число: ");
            int num2 = int.Parse(Console.ReadLine());
            Console.WriteLine($"Результат сложения: {math.Add(num1, num2)}");
            Console.WriteLine($"Результат умножения: {math.Multiply(num1, num2)}");
        }
    }
}
