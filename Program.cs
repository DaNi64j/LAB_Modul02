using System;

// --- DRY: Решение 1 (Использование методов) ---
// Проблема: В CreateOrder и UpdateOrder дублируется расчет totalPrice.
// Решение: Вынести общую логику в приватный метод.
public class OrderService
{
    private void ProcessOrder(string action, string productName, int quantity, double price)
    { 
        double totalPrice = quantity * price; 
        Console.WriteLine($"Order for {productName} {action}. Total: {totalPrice:C}");
    }

    public void CreateOrder(string productName, int quantity, double price)
    { 
        ProcessOrder("created", productName, quantity, price);
    }
    public void UpdateOrder(string productName, int quantity, double price)
    { 
        ProcessOrder("updated", productName, quantity, price);
    }
}

// --- DRY: Решение 2 (Использование базовых классов) ---
// Проблема: Классы Car и Truck имеют одинаковые методы Start и Stop.
// Решение: Создать базовый класс Vehicle, от которого они будут наследоваться.
public abstract class Vehicle
{
    protected abstract string VehicleType { get; }
    public void Start() => Console.WriteLine($"{VehicleType} is starting");
    public void Stop() => Console.WriteLine($"{VehicleType} is stopping");
}
public class Car : Vehicle
{
    protected override string VehicleType => "Car";
}
public class Truck : Vehicle
{
    protected override string VehicleType => "Truck";
}

// --- KISS: Решение 1 (Избегание абстракций) ---
// Проблема: Использование сложного паттерна "Команда" (через IOperation) для простого сложения.
// Решение: Заменить все на один простой класс с методом.
public class SimpleCalculator
{
    public int Add(int a, int b)
    {
        return a + b;
    }
}

// --- KISS: Решение 2 (Избегание шаблонов) ---
// Проблема: Шаблон Singleton усложняет код и тестирование без реальной необходимости.
// Решение: Использовать обычный класс и передавать его как зависимость.
public class SimpleService
{
    public void DoSomething() => Console.WriteLine("Doing something...");
}
public class Client
{
    private readonly SimpleService _service;
    // Зависимость передается через конструктор - это просто и гибко
    public Client(SimpleService service)
    {
        _service = service;
    }
    public void Execute()
    {
        _service.DoSomething();
    }
}

// --- YAGNI: Решение 1 (Избыточные абстракции) ---
// Проблема: Создание интерфейса IShape и класса Square, когда по факту нужен только Circle.
// Решение: Реализовать только то, что требуется сейчас - класс Circle.
public class Circle
{
    private readonly double _radius;
    public Circle(double radius)
    {
        _radius = radius;
    }
    public double CalculateArea()
    {
        return Math.PI * _radius * _radius;
    }
}

// --- YAGNI: Решение 2 (Излишняя параметризация) ---
// Проблема: Метод Add имеет лишний параметр shouldLog, который смешивает две ответственности.
// Решение: Метод должен делать только одно - считать сумму. Логирование - задача вызывающего кода.
public class MathOperations
{
    public int Add(int a, int b)
    {
        return a + b;
    }
}