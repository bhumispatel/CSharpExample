# 🧱 SOLID Principles in C#
1. Single Responsibility Principle (SRP)

A class should have only one reason to change.
Each class should focus on one job or responsibility.
Report class with generateReport() and PrintReport() methods is not a good idea since we need to modify the class if we need to add new report type.

2. Open/Closed Principle (OCP)

Classes should be open for extension, but closed for modification.
You shouldn’t have to modify an existing class to add new behavior — instead, you extend it.
Notification interface -> EmailNotification, SMSNotification -> NotificationService


3. Liskov Substitution Principle
Subtypes must be substitutable for their base type.
savingAccount class is a bankAccount class

4. Interface Segregation Principle
Clients should not be forced to implement methods they do not use.
Interface Bird with swim() method is not a good idea since not all birds can swim.

5. Dependency Inversion Principle
High-level modules should not depend on low-level modules. Both should depend on abstraction
using System;

interface IEngine
{
    void Start();
}

class PetrolEngine : IEngine
{
    public void Start() => Console.WriteLine("Petrol engine starting...");
}

class ElectricEngine : IEngine
{
    public void Start() => Console.WriteLine("Electric engine starting silently...");
}

class Car
{
    private readonly IEngine _engine;

    // Constructor Injection
    public Car(IEngine engine)
    {
        _engine = engine;
    }

    public void StartCar()
    {
        _engine.Start();
        Console.WriteLine("Car is running...");
    }
}

class Program
{
    static void Main()
    {
        // Injecting the dependency (Engine)
        Car petrolCar = new Car(new PetrolEngine());
        petrolCar.StartCar();

        Console.WriteLine();

        Car electricCar = new Car(new ElectricEngine());
        electricCar.StartCar();
    }
}    
