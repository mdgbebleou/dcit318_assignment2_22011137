using System;

// Interface
interface IMovable
{
    void Move();
}

// Car implements IMovable
class Car : IMovable
{
    public void Move()
    {
        Console.WriteLine("Car is moving on the road");
    }
}

// Bicycle implements IMovable
class Bicycle : IMovable
{
    public void Move()
    {
        Console.WriteLine("Bicycle is moving on the path");
    }
}

// Main program
class Program
{
    static void Main()
    {
        Console.WriteLine("Interfaces\n");

        IMovable car = new Car();
        IMovable bicycle = new Bicycle();

        car.Move();
        bicycle.Move();
    }
}