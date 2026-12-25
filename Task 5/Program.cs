namespace Task_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ILogger logger = new Logger();
            logger.Log("This is a test message.");
        }
    }
    public class Logger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine($"Logging: {message}");
        }
    }
    public interface ILogger
    {
        void Log(string message);
    }

}
