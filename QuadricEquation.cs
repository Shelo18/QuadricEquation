namespace Equation
{
    internal class Program
    {
        static void Main()
        {
            QuadraticEquation equation = new QuadraticEquation();

            while (true)
            {
                try
                {
                    Console.Write("Enter coefficient a: ");
                    equation.A = Convert.ToDouble(Console.ReadLine());
                    break;
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid input. Please enter a valid number");
                }
            }

            Console.Write("Enter coefficient b: ");
            equation.B = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter coefficient c: ");
            equation.C = Convert.ToDouble(Console.ReadLine());

            equation.PrintA();

            if (equation.HasRoots)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"The roots are: x1 = {equation.X1}, x2 = {equation.X2}");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("The equation has no real roots");
            }
            Console.ResetColor();
        }
    }

    class QuadraticEquation
    {
        private double _a;

        public double A
        {
            get
            {
                return _a;
            }
            set
            {
                if (value == 0)
                {
                    throw new ArgumentException("The coefficient 'a' cannot be zero");
                }
                _a = value;
            }
        }

        public double B { get; set; }
        public double C { get; set; }

        public double D
        {
            get
            {
                return Math.Pow(B, 2) - 4 * A * C;
            }
        }

        public bool HasRoots
        {
            get
            {
                return D >= 0;
            }
        }

        public double X1
        {
            get
            {
                if (!HasRoots)
                {
                    throw new InvalidOperationException("The equation has no real roots");
                }
                return (-B + Math.Sqrt(D)) / (2 * A);
            }
        }

        public double X2
        {
            get
            {
                if (!HasRoots)
                {
                    throw new InvalidOperationException("The equation has no real roots");
                }
                return (-B - Math.Sqrt(D)) / (2 * A);
            }
        }

        public void PrintA()
        {
            Console.WriteLine($"Coefficient a = {_a}");
        }

        public void GetRoots(out double x1, out double x2)
        {
            x1 = X1;
            x2 = X2;
        }
    }
}
