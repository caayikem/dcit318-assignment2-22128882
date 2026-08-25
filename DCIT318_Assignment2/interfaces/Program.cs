namespace interfaces
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car someCar = new Car();
            Bicycle someBicycle = new Bicycle();


            someCar.Move();
            someBicycle.Move();
        }
    }

    public interface IMovable
    {
        public void Move();
    }

    public class Car : IMovable
    {
        public void Move()
        {
            Console.WriteLine("Car is moving");
        }
    }

    public class Bicycle : IMovable
    {
        public void Move()
        {
            Console.WriteLine("\n\nBicycle is moving");
        }
    }
}
