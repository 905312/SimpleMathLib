using System;
using SimpleMathLib;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Тестирование библиотеки SimpleMathLib ===");

            try
            {
                // Проверка факториала
                int n1 = 5;
                Console.WriteLine($"Факториал {n1}: {MathFunctions.Factorial(n1)}");

                int n2 = 25;
                Console.WriteLine($"Факториал {n2} (Big): {MathFunctions.FactorialBig(n2)}");

                // Проверка прогрессий
                double a1 = 1, d = 2;
                int count = 10;
                Console.WriteLine($"Сумма арифметической прогрессии (a1={a1}, d={d}, n={count}): {MathFunctions.SumOfArithmeticProgression(a1, d, count)}");

                double b1 = 2, q = 3;
                Console.WriteLine($"Сумма геометрической прогрессии (b1={b1}, q={q}, n=5): {MathFunctions.SumOfGeometricProgression(b1, q, 5)}");

                // Проверка произвольного ряда (сумма квадратов)
                Console.WriteLine($"Сумма квадратов первых 5 чисел: {MathFunctions.SumOfSeries(i => i * i, 5)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
