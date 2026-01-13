using System;
using System.Numerics;

namespace SimpleMathLib
{
    /// <summary>
    /// Основной класс библиотеки SimpleMathLib, предоставляющий математические функции.
    /// </summary>
    public static class MathFunctions
    {
        #region Модуль Факториала

        /// <summary>
        /// Вычисляет факториал целого числа n.
        /// </summary>
        /// <param name="n">Неотрицательное целое число (0 <= n <= 20).</param>
        /// <returns>Факториал числа n.</returns>
        /// <exception cref="ArgumentException">Генерируется, если n меньше 0.</exception>
        /// <exception cref="OverflowException">Генерируется, если n больше 20, так как результат превышает лимит типа long.</exception>
        public static long Factorial(int n)
        {
            if (n < 0)
            {
                throw new ArgumentException("Число n не может быть отрицательным.", nameof(n));
            }

            if (n > 20)
            {
                throw new OverflowException("Для вычисления факториала n > 20 используйте метод FactorialBig.");
            }

            long result = 1;
            for (int i = 1; i <= n; i++)
            {
                result *= i;
            }

            return result;
        }

        /// <summary>
        /// Вычисляет факториал целого числа n для больших значений.
        /// </summary>
        /// <param name="n">Неотрицательное целое число.</param>
        /// <returns>Значение факториала в формате BigInteger.</returns>
        /// <exception cref="ArgumentException">Генерируется, если n меньше 0.</exception>
        public static BigInteger FactorialBig(int n)
        {
            if (n < 0)
            {
                throw new ArgumentException("Число n не может быть отрицательным.", nameof(n));
            }

            BigInteger result = 1;
            for (int i = 1; i <= n; i++)
            {
                result *= i;
            }

            return result;
        }

        #endregion

        #region Модуль Работы с Рядами

        /// <summary>
        /// Вычисляет сумму первых n членов арифметической прогрессии.
        /// </summary>
        /// <param name="a1">Первый член прогрессии.</param>
        /// <param name="d">Разность прогрессии.</param>
        /// <param name="n">Количество членов для суммирования.</param>
        /// <returns>Сумма n членов прогрессии.</returns>
        /// <exception cref="ArgumentException">Генерируется, если n меньше 0.</exception>
        public static double SumOfArithmeticProgression(double a1, double d, int n)
        {
            if (n < 0)
            {
                throw new ArgumentException("Количество членов n не может быть отрицательным.", nameof(n));
            }

            if (n == 0) return 0;

            // Sn = (2*a1 + (n-1)*d) * n / 2
            return (2 * a1 + (n - 1) * d) * n / 2.0;
        }

        /// <summary>
        /// Вычисляет сумму первых n членов геометрической прогрессии.
        /// </summary>
        /// <param name="b1">Первый член прогрессии.</param>
        /// <param name="q">Знаменатель прогрессии.</param>
        /// <param name="n">Количество членов для суммирования.</param>
        /// <returns>Сумма n членов прогрессии.</returns>
        /// <exception cref="ArgumentException">Генерируется, если n меньше 0.</exception>
        public static double SumOfGeometricProgression(double b1, double q, int n)
        {
            if (n < 0)
            {
                throw new ArgumentException("Количество членов n не может быть отрицательным.", nameof(n));
            }

            if (n == 0) return 0;

            if (Math.Abs(q - 1.0) < double.Epsilon)
            {
                return b1 * n;
            }

            // Sn = b1 * (1 - q^n) / (1 - q)
            return b1 * (1 - Math.Pow(q, n)) / (1 - q);
        }

        /// <summary>
        /// Вычисляет сумму первых n членов произвольного числового ряда по заданной формуле.
        /// </summary>
        /// <param name="termFormula">Делегат, определяющий формулу общего члена ряда (принимает индекс члена).</param>
        /// <param name="n">Количество членов для суммирования.</param>
        /// <returns>Сумма ряда.</returns>
        /// <exception cref="ArgumentException">Генерируется, если n меньше 0.</exception>
        public static double SumOfSeries(Func<int, double> termFormula, int n)
        {
            if (n < 0)
            {
                throw new ArgumentException("Количество членов n не может быть отрицательным.", nameof(n));
            }

            double sum = 0;
            for (int i = 1; i <= n; i++)
            {
                sum += termFormula(i);
            }

            return sum;
        }

        #endregion
    }
}
