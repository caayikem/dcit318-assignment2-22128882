namespace abstractClassesAndMethods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Circle myCircle = new Circle(5);
            Rectangle myRectangle = new Rectangle(7, 5);

            Console.WriteLine($"The area of the circle is {myCircle.GetArea():F2} square units.");
            Console.WriteLine($"\n\nThe area of the recctangle is {myRectangle.GetArea():F2} square units.");
        }
    }

    public abstract class Shape
    {
        public abstract double GetArea();
    }

    // Derived class Circle
    public class Circle : Shape
    {
        public double Radius { get; set; }

        public Circle(double radius)
        {
           Radius = radius;
        }

        public override double GetArea()
        {
            return Math.PI * Radius * Radius;
        }
    }

    // Derived class Rectangle
    public class Rectangle : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public override double GetArea()
        {
            return Width * Height;
        }
    }
}
