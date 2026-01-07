namespace ConsoleApp2
{
    abstract class GeometricFigure
    {
        public abstract double GetArea();
        public abstract double GetPerimeter();

        public virtual void Print()
        {
            Console.WriteLine(
                $"Area: {GetArea():F2}, Perimeter: {GetPerimeter():F2}"
            );
        }
    }

    class Triangle : GeometricFigure
    {
        private double a;
        private double b;
        private double c;

        public Triangle(double a, double b, double c)
        {
            if (a > 0 && b > 0 && c > 0 &&
                a + b > c && a + c > b && b + c > a)
            {
                this.a = a;
                this.b = b;
                this.c = c;
            }
            else
            {
                this.a = this.b = this.c = 0;
            }
        }

        public override double GetPerimeter()
        {
            return a + b + c;
        }

        public override double GetArea()
        {
            double p = GetPerimeter() / 2;
            return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
        }

        public override void Print()
        {
            Console.WriteLine($"Triangle: a={a}, b={b}, c={c}");
            base.Print();
        }
    }

    class Square : GeometricFigure
    {
        private double side;

        public Square(double side)
        {
            this.side = side > 0 ? side : 0;
        }

        public override double GetPerimeter()
        {
            return 4 * side;
        }

        public override double GetArea()
        {
            return side * side;
        }

        public override void Print()
        {
            Console.WriteLine($"Square: side={side}");
            base.Print();
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            GeometricFigure[] figures =
         {
                new Triangle(3, 4, 5),
                new Square(6)
            };

            foreach (var figure in figures)
            {
                figure.Print();
                Console.WriteLine("====");
            }
        }
    }
}
