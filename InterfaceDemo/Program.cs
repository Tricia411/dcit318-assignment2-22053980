using System;

// Defining an interface
interface IMovable
{
    void Move(); // Interface method (no implementation)
}

// Car class implements IMovable interface
class Car : IMovable
{
    // Implementing Move method
    public void Move()
    {
        Console.WriteLine("Car is moving");
    }
}

// Bicycle class implements IMovable interface
class Bicycle : IMovable
{
    // Implementing Move method
    public void Move()
    {
        Console.WriteLine("Bicycle is moving");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Creating instances using interface reference
        IMovable car = new Car();
        IMovable bicycle = new Bicycle();

        // Calling Move method - demonstrates interface polymorphism
        car.Move();
        bicycle.Move();
    }
}