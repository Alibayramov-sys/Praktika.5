namespace Praktika
{
    class Program
    {
        static void Main(string[] args)
        {
            IAnimal dog = new dog();
            dog.MakeSound();
        }
        public interface IAnimal
        {
            void MakeSound();
        }
        public class dog : IAnimal
        {
            public void MakeSound()
            {
                Console.WriteLine(" Dog Barks");
            }
        }
    }

}