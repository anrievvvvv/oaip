
namespace CalculationLib
{
    public class Class1
    {
        public double Plus(double a, double b)
        {
            return a + b;
        }
        public double Minus(double a, double b)
        {
            return a - b;
        }
        public double Multiply(double a, double b)
        {
            return (a * b);
        }
        public double Divide(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("на 0 делить нельзя");
                return 0;
            }
            return a / b;
        }
    }
}
