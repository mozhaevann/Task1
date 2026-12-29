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

            // Проверка деления на ноль
            if (denominator == 0)
            {
                Console.WriteLine("Ошибка: деление на ноль. Знаменатель равен 0.");
                return;
            }

            double y = numerator / denominator;

            // Выводим результат
            Console.WriteLine($"y = {y}");
        }

        /// <summary>
        /// Считывает число с клавиатуры.
        /// </summary>
        /// <param name="message"> Надпись для пользователя. </param>
        /// <returns> Число. </returns>
        private static double GetNumber(string message)
        {
            Console.Write(message);
            string input = Console.ReadLine();
            return double.Parse(input);
        }
    }
}
