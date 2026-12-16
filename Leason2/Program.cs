using System;
using Leason2;
using Leason1;

namespace Leason2
{
    class Program
    {
        static void Main(string[] args)
        {

            while (true)
            {
                var answer2 = Console.ReadKey(true).Key;    

                // Создаем экземпляр HMath
                HMath _clsmath = new HMath();

                // Console.WriteLine("--- Проверка через HMath ---");
                // Console.WriteLine(_clsmath.Factorial(5));
                // Console.WriteLine(_clsmath.Max(new double[] { 2, 5, 5, 8, 9 }));
                // Console.WriteLine(_clsmath.Min(new double[] { 2, 5, 5, 8, 9 }));
                // Console.WriteLine(_clsmath.Sum(new double[] { 2, 5, 5, 8, 9 }));

                Console.WriteLine("\nТест внутреннего метода:");
                _clsmath.Test2();

                Console.WriteLine("Нажмите Enter для продолжения или ESC для выхода");
                if (answer2 == ConsoleKey.Escape)
                {
                    break;
                }


            }
        }
    }
}