using System;

// Base class
class Animal
{
    // Virtual method that can be overridden
    public virtual void MakeSound()
    {
        Console.WriteLine("Some generic sound");
    }
}

// Derived class Dog inherits from Animal
class Dog : Animal
{
    // Overriding MakeSound method
    public override void MakeSound()
    {
        Console.WriteLine("Bark");
    }
}

// Derived class Cat inherits from Animal
class Cat : Animal
{
    // Overriding MakeSound method
    public override void MakeSound()
    {
        Console.WriteLine("Meow");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Creating instances of each class
        Animal animal = new Animal();
        Animal dog = new Dog();
        Animal cat = new Cat();

        // Calling MakeSound method on each instance
        // Demonstrates polymorphism
        animal.MakeSound();
        dog.MakeSound();
        cat.MakeSound();
    }
}