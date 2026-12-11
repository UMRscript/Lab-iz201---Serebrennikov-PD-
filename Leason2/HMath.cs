using System;
using Leason1; // Подключаем пространство имен из Leason1
using Leason2;

namespace Leason2
{
    public class HMath
    {
        // Используем MMath (или Math) как поле для работы
        private readonly MMath _mathEngine = new MMath();

        public long Factorial(int number) => _mathEngine.Factorial(number);
        public double Sum(double[] numbers) => _mathEngine.Sum(numbers);
        public double Max(double[] numbers) => _mathEngine.Max(numbers);
        public double Min(double[] numbers) => _mathEngine.Min(numbers);

        
        public void Test2()
        {
            Console.WriteLine($"Факториал 5 из HMath: {Factorial(5)}");
            Console.WriteLine($"Сумма из HMath: {Sum(new double[] { 2, 5, 5, 8, 9 })}");
        }
    }
}