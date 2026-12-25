namespace Task2
{
    public interface IVehicle
    {
        void Start();
        void Stop();
    }
    public class Car : IVehicle
    {
        static void Main(string[] args)
        {
            IVehicle car = new Car();
            car.Start();
            car.Stop();
        }
        public void Start()
        {
            Console.WriteLine("Car started");
        }
        public void Stop()
        {
            Console.WriteLine("Car stopped");
        }
    } 
}
