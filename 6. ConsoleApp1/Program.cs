using CalculationLib;
Class1 calc = new Class1();
Console.Write("введитк первое число");
double a = Convert.ToDouble(Console.ReadLine());

Console.Write("введите второе число");
double b = Convert.ToDouble(Console.ReadLine());

Console.WriteLine($"сложение:{calc.Plus(a, b)}");
Console.WriteLine($"вычитание:{calc.Minus(a, b)}");
Console.WriteLine($"умножение:{calc.Multiply(a, b)}");
Console.WriteLine($"деление:{calc.Divide(a, b)}");
