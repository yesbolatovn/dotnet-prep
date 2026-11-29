# C# basics: classes, interfaces, access modifiers and more

Read this first if any of these words feel unsure.

**To run any example:** `dotnet new console -o ~/try-basics`, replace `Program.cs` with the code, then `dotnet run`. In such a file the running code comes first and the types come after it.

## 1. Class and object

A **class** is a blueprint; an **object** is one thing built from it.

```csharp
var ann = new Person("Ann", 30);      // 5. create an object
ann.Birthday();                       // 6. call a method
Console.WriteLine(ann.Describe());    // Ann is 31

public class Person                   // 1. declare the class
{
    public string Name { get; }       // 2. properties hold data
    public int Age { get; private set; }

    public Person(string name, int age)   // 3. constructor sets the start state
    {
        Name = name;
        Age = age;
    }

    public void Birthday() => Age++;      // 4. methods are behaviour
    public string Describe() => $"{Name} is {Age}";
}
```

**Steps**
1. `class` plus a name in PascalCase.
2. `{ get; }` can only be set in the constructor; `private set` can only be changed inside the class.
3. A constructor has the class name and no return type.
4. Methods work on the object's own data.
5. `new` creates the object and runs the constructor.
6. Use the dot to call members.

## 2. Fields and properties

A **field** is a variable inside a class. A **property** controls access to data.

```csharp
var account = new Account { Owner = "Ann" };   // 3
account.Deposit(100);
Console.WriteLine($"{account.Owner}: {account.Balance}");   // Ann: 100

public class Account
{
    private decimal _balance;                  // 1. private field

    public decimal Balance => _balance;        // 2. read-only property
    public required string Owner { get; init; }

    public void Deposit(decimal amount)
    {
        if (amount <= 0) throw new ArgumentException("Amount must be positive");
        _balance += amount;
    }
}
```

**Steps:** (1) hide the data; (2) expose it read-only; (3) `required` forces the caller to set `Owner`, and `init` allows that only while creating. The balance can change only through `Deposit`, which checks the rule. This is **encapsulation**.

## 3. Access modifiers: public, private and so on

| Modifier | Who can access it |
|---|---|
| `public` | everyone |
| `private` | only the same class (or struct) |
| `protected` | the same class and classes that inherit from it |
| `internal` | anything in the same project (assembly) |
| `protected internal` | same project **or** inheriting classes anywhere |
| `private protected` | inheriting classes **in the same project** only |
| `file` | only the same source file (types only) |

**Defaults:** class members are `private`; top-level classes are `internal`; interface members are `public`.

```csharp
var dog = new Dog();
dog.Introduce();                 // I am Rex, id 7
Console.WriteLine(dog.Id);       // public: allowed
// dog.name                      // error: protected
// dog.secret                    // error: private

public class Animal
{
    private string secret = "hidden";        // Animal only
    protected string name = "Rex";           // Animal and Dog
    internal int Code = 1;                   // this project
    public int Id { get; } = 7;              // everyone
}

public class Dog : Animal
{
    public void Introduce() => Console.WriteLine($"I am {name}, id {Id}");
}
```

**Steps:** `Dog` can read `name` because it inherits from `Animal`; outside code cannot. Rule of thumb: start with `private` and open up only when needed.

## 4. Interface: what it is and how to use it

An **interface** is a contract: it says *what* a type can do, not *how*. A class that implements it must provide every member.

```csharp
List<IShape> shapes = [new Square(2), new Circle(1)];       // 4

foreach (IShape shape in shapes)                            // 5
    Console.WriteLine($"{shape.Name}: {shape.Area():F2}");
// Square: 4.00
// Circle: 3.14

public interface IShape                                     // 1. the contract
{
    string Name { get; }
    double Area();
}

public class Square(double side) : IShape                   // 2. implement it
{
    public string Name => "Square";
    public double Area() => side * side;                    // 3. own logic
}

public class Circle(double radius) : IShape
{
    public string Name => "Circle";
    public double Area() => Math.PI * radius * radius;
}
```

**Steps**
1. Declare the members, with names starting with `I`.
2. `: IShape` promises to implement them.
3. Each class does it its own way.
4. Both fit in a list of the interface type.
5. The loop does not care which class it has. This is **polymorphism**.

**Why use interfaces:** swap implementations, test with fakes, use dependency injection, add new types without changing existing code. A class can implement **several** interfaces but inherit **one** class.

## 5. Inheritance, virtual and override

```csharp
Employee boss = new Manager("Bob");
Console.WriteLine(boss.Role());       // Manager Bob

public class Employee(string name)              // base class
{
    protected string Name => name;
    public virtual string Role() => $"Employee {Name}";   // 1
}

public class Manager(string name) : Employee(name)        // 2
{
    public override string Role() => $"Manager {Name}";   // 3
}
```

**Steps:** (1) `virtual` allows replacing; (2) `: Employee(name)` inherits and passes the value to the base constructor; (3) `override` replaces it, so the object's real type decides. `sealed` on a class forbids inheriting from it.

## 6. Abstract class

A half-finished class: it can share code and force subclasses to fill gaps. You cannot create it with `new`.

```csharp
Report report = new SalesReport();
report.Print();      // == Report ==   then   Sales: 100

public abstract class Report
{
    public void Print()                        // 1. shared code
    {
        Console.WriteLine("== Report ==");
        Console.WriteLine(Body());
    }
    protected abstract string Body();          // 2. must be written by subclasses
}

public class SalesReport : Report
{
    protected override string Body() => "Sales: 100";   // 3
}
```

| | Interface | Abstract class |
|---|---|---|
| Fields and constructors | no instance fields or constructors | yes |
| How many per class | many | one |
| Meaning | "can do" | "is a" |

## 7. Static members

Belong to the class itself, not to an object.

```csharp
new Ticket(); new Ticket();
Console.WriteLine(Ticket.Count);          // 2
Console.WriteLine(Maths.Double(5));       // 10

public class Ticket
{
    public static int Count { get; private set; }   // one value shared by all
    public Ticket() => Count++;
}

public static class Maths                           // cannot be instantiated
{
    public static int Double(int x) => x * 2;
}
```

**Steps:** call static members through the class name; every `Ticket` updates the same counter.

## 8. Other kinds of types

```csharp
var p1 = new Point(1, 2);
var p2 = p1;                       // struct: a copy
var u1 = new User("Ann");
Console.WriteLine(u1 == new User("Ann"));   // True: record compares values
Console.WriteLine(Status.Paid);             // Paid
Console.WriteLine((int)Status.Paid);        // 1

public readonly record struct Point(int X, int Y);  // small value type
public record User(string Name);                    // data object
public enum Status { New, Paid, Cancelled }         // named constants
```

| Type | Use it for |
|---|---|
| `class` | objects with behaviour and identity (default choice) |
| `struct` | small values such as coordinates; copied on assignment |
| `record` | data carriers such as DTOs; compared by value |
| `enum` | a fixed set of options |
| `interface` | contracts |
| `delegate` | a reference to a method |

## 9. Method building blocks

```csharp
Console.WriteLine(Greet("Ann"));                       // Hello, Ann
Console.WriteLine(Greet("Ann", greeting: "Hi"));       // Hi, Ann
Console.WriteLine(Sum(1, 2, 3));                       // 6
Console.WriteLine(First(new[] { "a", "b" }));          // a

static string Greet(string name, string greeting = "Hello") => $"{greeting}, {name}";
static int Sum(params int[] values) => values.Sum();   // any number of arguments
static T First<T>(T[] items) => items[0];              // generic: works for any type
```

**Steps:** a default value makes a parameter optional; a named argument says which one you set; `params` collects arguments into an array; `<T>` is filled in by the compiler. **Overloading** means several methods with the same name and different parameters.

## 10. Namespaces and project layout

```csharp
namespace Shop.Orders;          // groups related types

public class Order { }
```

```csharp
using Shop.Orders;              // in another file, to use Order by its short name
```

Usual habit: one public type per file, file named after the type. A **solution** (`.sln`) holds **projects** (`.csproj`), and each project builds one assembly.

## Quick check

Answer aloud, then open.

<details><summary><b>Class vs object?</b></summary>

The class is the definition; an object is an instance created from it with `new`.
</details>

<details><summary><b>Can you create an instance of an interface or abstract class?</b></summary>

No. You create a class that implements or inherits it, and may store it in a variable of the interface or abstract type.
</details>

<details><summary><b>What is the difference between private and protected?</b></summary>

`private` is visible only inside the class; `protected` also inside classes that inherit from it.
</details>

<details><summary><b>Field vs property?</b></summary>

A field is stored data. A property is accessed like data but runs `get`/`set` code, so it can validate or restrict.
</details>

<details><summary><b>Overloading vs overriding?</b></summary>

Overloading: same name, different parameters, chosen at compile time. Overriding: a subclass replaces a virtual method, chosen at run time.
</details>

## Next

[Types and memory](01-csharp.md), [OOP and SOLID](02-oop-solid-patterns.md), [dependency injection](10-dependency-injection.md), [design patterns](12-design-patterns.md).
