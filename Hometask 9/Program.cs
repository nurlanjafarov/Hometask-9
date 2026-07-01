using System;
namespace Hometask_9
{
    abstract class Device
    {
        public string DescInfo { get; set; }
        public string Model { get; set; }
        protected Device(string model, string desc) { DescInfo = desc; Model = model; }
        public void Show() => Console.WriteLine($"Model: {Model} | Info: {DescInfo}");
        public abstract void Sound();
    }
    class Microwave : Device { public Microwave(string m, string d) : base(m, d) { } public override void Sound() => Console.WriteLine("Microwave: DD DD"); }
    class Steamboat : Device { public Steamboat(string m, string d) : base(m, d) { } public override void Sound() => Console.WriteLine("Steamboat: vvvvvvvvvvv"); }
    class Kettle : Device { public Kettle(string m, string d) : base(m, d) { } public override void Sound() => Console.WriteLine("Kettle: bulbulbulbul"); }
    class Car : Device { public Car(string m, string d) : base(m, d) { } public override void Sound() => Console.WriteLine("Car: ağğğğğğağğğğğğğğğğğağğğğğğğğğğ prr pat pat pat"); }

    abstract class Shape { public abstract double Area(); public string Name { get; set; } }

    class Circle : Shape { public double R; public Circle(double r) { R = r; Name = "Circle"; } public override double Area() => Math.PI * R * R; }
    class Trapezium : Shape { public double A, B, H; public Trapezium(double a, double b, double h) { A = a; B = b; H = h; Name = "Trapezium"; } public override double Area() => ((A + B) / 2) * H; }
    class RightTriangle : Shape { public double B, H; public RightTriangle(double b, double h) { B = b; H = h; Name = "Triangle"; } public override double Area() => (B * H) / 2; }
    class Rectangle : Shape { public double W, H; public Rectangle(double w, double h) { W = w; H = h; Name = "Rectangle"; } public override double Area() => W * H; }

    class Program
    {
        static void Main()
        {
            Shape[] shapes = { new Circle(7), new Trapezium(4, 8, 5), new RightTriangle(4, 6), new Rectangle(5, 10) };
            foreach (var s in shapes) Console.WriteLine($"{s.Name} area: {s.Area():F2}");

            Device[] devices = { new Microwave("ROKOS", "3000w"), new Steamboat("Zodiac", "Gasoline"), new Kettle("OZevim", "1200W"), new Car("Toyota", "222hp") };
            foreach (var d in devices) { d.Sound(); d.Show(); Console.WriteLine("---"); }
        }
    }
}