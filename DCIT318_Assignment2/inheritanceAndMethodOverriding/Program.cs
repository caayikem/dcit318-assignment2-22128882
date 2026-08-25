namespace inheritanceAndMethodOverriding
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Animal someAnimal = new Animal();
            Dog someDog = new Dog();
            Cat someCat = new Cat();

            someAnimal.MakeSound();
            someDog.MakeSound();
            someCat.MakeSound();
        }

        
    }

    public class Animal
    {
        public virtual void MakeSound()
        {
            Console.WriteLine("\nSome generic sound");
        }

    }

    public class Dog : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("\nBark");
        }
    }

    public class Cat : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("\nMeow");
        }
    }
}
