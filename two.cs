using System;

class Vehicle
{
    public string Make { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
}

class Truck : Vehicle
{
    public void DisplayDetails()
    {
        Console.WriteLine("Truck Details:");
        Console.WriteLine($"Make: {Make}, Model: {Model}, Year: {Year}");
        Console.WriteLine("-----------------------------");
    }
}

class Bus : Vehicle
{
    public void DisplayDetails()
    {
        Console.WriteLine("Bus Details:");
        Console.WriteLine($"Make: {Make}, Model: {Model}, Year: {Year}");
        Console.WriteLine("-----------------------------");
    }
}