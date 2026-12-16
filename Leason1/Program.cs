using System;
using Leason1;

namespace Leason1
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {

                var answer = Console.ReadKey(true).Key;

                var myMath = new MMath();
                double[] myNumbers = { 1.5, 2.5, 3.0, 4.0 };

                Console.WriteLine("--- Проверка методов ---");
                Console.WriteLine($"Факториал 5: {myMath.Factorial(5)}");
                Console.WriteLine($"Массив чисел: [{string.Join(", ", myNumbers)}]");
                Console.WriteLine($"Сумма: {myMath.Sum(myNumbers)}");
                Console.WriteLine($"Максимум: {myMath.Max(myNumbers)}");
                Console.WriteLine($"Минимум: {myMath.Min(myNumbers)}");

                Console.WriteLine("Нажмите Enter для продолжения или ESC для выхода");
                if (answer == ConsoleKey.Escape)
                {
                    break; //Конец цикла
                }

            }
        }
    }
}