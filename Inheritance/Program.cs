using System;

// Base class
class Animal
{
    public virtual void MakeSound()
    {
        Console.WriteLine("Some generic sound");
    }
}

// Derived class Dog
class Dog : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("🐶 Bark");
    }
}

// Derived class Cat
class Cat : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("🐱 Meow");
    }
}

// Main program
class Program
{
    static void Main()
    {
        Console.WriteLine("Inheritance & Method Overriding \n");

        Animal animal = new Animal();
        Animal dog = new Dog();  // Polymorphism
        Animal cat = new Cat();  // Polymorphism

        animal.MakeSound();
        dog.MakeSound();
        cat.MakeSound();
    }
}