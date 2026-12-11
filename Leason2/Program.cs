using System;
using Leason2;
using Leason1;

namespace Leason2
{
    class Program
    {
        static void Main(string[] args)
        {
            // Создаем экземпляр HMath
            HMath _clsmath = new HMath();

            Console.WriteLine("--- Проверка через HMath ---");
            Console.WriteLine(_clsmath.Factorial(5));
            Console.WriteLine(_clsmath.Max(new double[] { 2, 5, 5, 8, 9 }));
            Console.WriteLine(_clsmath.Min(new double[] { 2, 5, 5, 8, 9 }));
            Console.WriteLine(_clsmath.Sum(new double[] { 2, 5, 5, 8, 9 }));

            Console.WriteLine("\nТест внутреннего метода:");
            _clsmath.Test2();

            Console.ReadKey();
        }
    }
}