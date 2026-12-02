using System;

class Square
{
    public double X { get; set; }
    public double Y { get; set; }
    public double Side { get; set; }

    public Square()
    {
        X = 0;
        Y = 0;
        Side = 1;
    }

    public Square(double x, double y, double side)
    {
        X = x;
        Y = y;
        Side = side;
    }

    public double CalculateArea()
    {
        return Side * Side;
    }
}

class Cub : Square
{
    public Cub() : base()
    {
    }

    public Cub(double x, double y, double side)
        : base(x, y, side)
    {
    }

    public double CalculateFaceArea()
    {
        return CalculateArea();
    }

    public double CalculateSurfaceArea()
    {
        return 6 * CalculateArea();
    }
}

class Program
{
    static void Main()
    {
        Square square = new Square(2, 3, 4);

        Console.WriteLine("Square:");
        Console.WriteLine($"X: {square.X}");
        Console.WriteLine($"Y: {square.Y}");
        Console.WriteLine($"Side: {square.Side}");
        Console.WriteLine($"Area: {square.CalculateArea()}");

        Cub cub = new Cub(1, 2, 5);

        Console.WriteLine("\nCub:");
        Console.WriteLine($"X: {cub.X}");
        Console.WriteLine($"Y: {cub.Y}");
        Console.WriteLine($"Side: {cub.Side}");
        Console.WriteLine($"Face area: {cub.CalculateFaceArea()}");
        Console.WriteLine($"Total surface area: {cub.CalculateSurfaceArea()}");
    }
}
