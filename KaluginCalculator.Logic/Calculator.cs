using System;

namespace KaluginCalculator.Logic
{
    public class Calculator
    {
        public double Add(double a, double b) => a + b;

        public double Subtract(double a, double b) => a - b;

        public double Multiply(double a, double b) => a * b;

        public double Divide(double a, double b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Ошибка: деление на ноль невозможно.");
            }
            return a / b;
        }

        public double Power(double a, double b)
        {
            double result = Math.Pow(a, b);
            if (double.IsNaN(result) || double.IsInfinity(result))
            {
                throw new ArithmeticException("Ошибка: недопустимая операция возведения в степень.");
            }
            return result;
        }
    }
}
