using System;

// Abstract class Shape
abstract class Shape
{
    // Abstract method - must be implemented by derived classes
    public abstract double GetArea();
}

// Circle class inherits from Shape
class Circle : Shape
{
    public double Radius { get; set; }

    public Circle(double radius)
    {
        Radius = radius;
    }

    // Implementing abstract method to calculate area of circle
    public override double GetArea()
    {
        return Math.PI * Radius * Radius;
    }
}

// Rectangle class inherits from Shape
class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }

    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    // Implementing abstract method to calculate area of rectangle
    public override double GetArea()
    {
        return Width * Height;
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Creating instances
        Circle circle = new Circle(5);
        Rectangle rectangle = new Rectangle(4, 6);

        // Displaying areas
        Console.WriteLine($"Area of Circle: {circle.GetArea()}");
        Console.WriteLine($"Area of Rectangle: {rectangle.GetArea()}");
    }
}