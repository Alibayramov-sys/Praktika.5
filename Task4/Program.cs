namespace Task4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IShape circle = new Circle
            {
                radius = 5
            };
            IShape rectangle = new Rectangle
            {
                length = 10,
                width = 5
            };
            circle.CalculateArea();
            rectangle.CalculateArea();
        }
    }
    public interface IShape
    {
        void CalculateArea();
    }
    public class Rectangle : IShape
    {
        public double length { get; set; }
        public double width { get; set; }
        public void CalculateArea()
        {
            double area = length * width;
            Console.WriteLine($"Rectangle Area: {area}");
        }
    }
    public class Circle : IShape
    {
        public double radius { get; set; }
        public void CalculateArea()
        {
            double area = Math.PI * radius * radius;
            Console.WriteLine($"Circle Area: {area}");
        }
    }

}