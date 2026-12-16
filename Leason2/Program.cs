using System;
using Leason2;
using Leason1;

namespace Leason2
{
    class Program
    {
        static void Main(string[] args)
        {
            HMath _clsmath = new HMath(); // создаём экземпляр один раз до цикла

            while (true)
            {
                Console.Clear();
                Console.WriteLine("МЕНЮ");
                Console.WriteLine("1. Вычисление факториала");
                Console.WriteLine("2. Сумма чисел");
                Console.WriteLine("3. Нахождение максимума");
                Console.WriteLine("4. Нахождение минимума");
                Console.WriteLine("Нажмите Escape для выхода.");
                Console.Write("Ваш выбор (1-4): ");

                // Читаем именно клавишу без Enter
                ConsoleKeyInfo keyInfo = Console.ReadKey(true);

                if (keyInfo.Key == ConsoleKey.Escape)
                {
                    Console.WriteLine("\nВыход из программы...");
                    break;
                }

                switch (keyInfo.Key)
                {
                    case ConsoleKey.D1:
                    case ConsoleKey.NumPad1:
                        Console.WriteLine("1");
                        DoFactorial(_clsmath);
                        break;

                    case ConsoleKey.D2:
                    case ConsoleKey.NumPad2:
                        Console.WriteLine("2");
                        DoSum(_clsmath);
                        break;

                    case ConsoleKey.D3:
                    case ConsoleKey.NumPad3:
                        Console.WriteLine("3");
                        DoMax(_clsmath);
                        break;

                    case ConsoleKey.D4:
                    case ConsoleKey.NumPad4:
                        Console.WriteLine("4");
                        DoMin(_clsmath);
                        break;

                    default:
                        Console.WriteLine("\nНеверная клавиша!");
                        break;
                }

                Console.WriteLine("\nНажмите любую клавишу для продолжения или клавишу escape для выхода)...");
                if (Console.ReadKey(true).Key == ConsoleKey.Escape)
                {
                    Console.WriteLine("\nВыход...");
                    break;
                }
            }
        }

        static void DoFactorial(HMath math)
        {
            Console.Write("\nВведите целое число (n >= 0): ");
            if (int.TryParse(Console.ReadLine(), out int n) && n >= 0)
                Console.WriteLine($"Факториал {n} = {math.Factorial(n)}");
            else
                Console.WriteLine("Ошибка: нужно целое неотрицательное число.");
        }

        static void DoSum(HMath math)
        {
            double[] numbers = ReadNumbers();
            if (numbers != null)
                Console.WriteLine($"Сумма = {math.Sum(numbers)}");
        }

        static void DoMax(HMath math)
        {
            double[] numbers = ReadNumbers();
            if (numbers != null)
                Console.WriteLine($"Максимум = {math.Max(numbers)}");
        }

        static void DoMin(HMath math)
        {
            double[] numbers = ReadNumbers();
            if (numbers != null)
                Console.WriteLine($"Минимум = {math.Min(numbers)}");
        }

        static double[] ReadNumbers()
        {
            Console.WriteLine("Введите числа через пробел (например: 2 5 8,5):");
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Пустой ввод.");
                return null;
            }

            string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            double[] numbers = new double[parts.Length];

            for (int i = 0; i < parts.Length; i++)
            {
                string normalized = parts[i].Replace(',', '.');
                if (!double.TryParse(normalized,
                        System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture,
                        out numbers[i]))
                {
                    Console.WriteLine($"Ошибка: '{parts[i]}' не является числом.");
                    return null;
                }
            }

            return numbers;
        }
    }
}