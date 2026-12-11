namespace Leason1
{
    public sealed class MMath : Math
    {
        public override long Factorial(int number)
        {
            if (number < 0) throw new ArgumentException("Число не может быть отрицательным");
            long result = 1;
            for (int i = 2; i <= number; i++)
            {
                result *= i;
            }
            return result;
        }

        public override double Sum(double[] numbers)
        {
            double result = 0.0;
            foreach (var elm in numbers)
            {
                result += elm;
            }
            return result;
        }

        public override double Max(double[] numbers)
        {
            double result = numbers[0];
            foreach (var elm in numbers)
            {
                if (elm > result) result = elm;
            }
            return result;
        }

        public override double Min(double[] numbers)
        {
            double result = numbers[0];
            foreach (var elm in numbers)
            {
                if (elm < result) result = elm;
            }
            return result;
        }
    }
}