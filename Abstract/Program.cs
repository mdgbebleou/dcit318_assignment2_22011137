using System;

// Abstract base class
abstract class Shape
{
    public abstract double GetArea();
}

// Circle implementation
class Circle : Shape
{
    private double radius;

    public Circle(double radius)
    {
        this.radius = radius;
    }

    public override double GetArea()
    {
        return Math.PI * radius * radius;
    }
}

// Rectangle implementation
class Rectangle : Shape
{
    private double width, height;

    public Rectangle(double width, double height)
    {
        this.width = width;
        this.height = height;
    }

    public override double GetArea()
    {
        return width * height;
    }
}

// Main program
class Program
{
    static void Main()
    {
        Console.WriteLine("📐 Abstract Classes\n");

        Circle circle = new Circle(5.0);
        Rectangle rectangle = new Rectangle(4.0, 6.0);

        Console.WriteLine($"Circle (radius 5): Area = {circle.GetArea():F2}");
        Console.WriteLine($"Rectangle (4x6): Area = {rectangle.GetArea():F2}");
    }
}