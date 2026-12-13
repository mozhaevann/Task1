using System;

namespace Tassk1_1
{
    internal class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args"> Аргументы. </param>
        static void Main(string[] args)
        {
            // Считываем значения переменных с клавиатуры
            double a = GetNumber("a = ");
            double b = GetNumber("b = ");
            double c = GetNumber("c = ");
            double x = GetNumber("x = ");

            // Вычисляем значение функции
            // y = (a * |x| + (4/3)*b) / (c * x^2 + sqrt(x^4 + 1))
            double numerator = a * Math.Abs(x) + (4.0 / 3.0) * b;
            double denominator = c * Math.Pow(x, 2) + Math.Sqrt(Math.Pow(x, 4) + 1);
            double y = numerator / denominator;

            // Выводим результат
            Console.WriteLine($"y = {y}");
        }

        /// <summary>
        /// Считывает число с клавиатуры.
        /// </summary>
        /// <param name="message"> Надпись для пользователя. </param>
        /// <returns> Число.</returns>
        private static double GetNumber(string message)
        {
            Console.Write(message);
            string input = Console.ReadLine();
            // Используем TryParse для безопасности (если введут не число, программа не упадет)
            // Но если вам нужно строго как в оригинале, можно оставить double.Parse(input)
            if (double.TryParse(input, out double result))
            {
                return result;
            }
            else
            {
                Console.WriteLine("Ошибка: введено не число. Будет использован 0.");
                return 0;
            }
        }
    }
}
