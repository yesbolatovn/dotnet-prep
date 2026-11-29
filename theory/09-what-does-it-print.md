# "What does this print?"

Write your answer on paper before opening.

### 1
```csharp
var actions = new List<Action>();
for (int i = 0; i < 3; i++) actions.Add(() => Console.Write(i));
foreach (var a in actions) a();
```
<details><summary>Answer</summary>

`333`. All lambdas share the one `for` variable. (A `foreach` variable is fresh each iteration.)
</details>

### 2
```csharp
var numbers = new List<int> { 1, 2 };
var query = numbers.Where(n => n > 1);
numbers.Add(3);
Console.WriteLine(query.Count());
```
<details><summary>Answer</summary>

`2`. Deferred execution: the query runs at `Count()`.
</details>

### 3
```csharp
struct Point { public int X; }
var a = new Point { X = 1 };
var b = a;
b.X = 2;
Console.WriteLine(a.X);
```
<details><summary>Answer</summary>

`1`. Structs are copied. With a class it would be `2`.
</details>

### 4
```csharp
object x = "hello";
object y = new string("hello".ToCharArray());
Console.WriteLine(x == y);
Console.WriteLine(x.Equals(y));
```
<details><summary>Answer</summary>

`False`, `True`. `==` on `object` compares references; `Equals` is virtual and compares text.
</details>

### 5
```csharp
class Base { public virtual string A() => "Base"; public string B() => "Base"; }
class Derived : Base { public override string A() => "Derived"; public new string B() => "Derived"; }

Base o = new Derived();
Console.WriteLine($"{o.A()} {o.B()}");
```
<details><summary>Answer</summary>

`Derived Base`.
</details>

### 6
```csharp
int i = 1;
object boxed = i;
i = 2;
Console.WriteLine($"{boxed} {i}");
```
<details><summary>Answer</summary>

`1 2`. Boxing copies.
</details>

### 7
```csharp
int Test() { int x = 1; try { return x; } finally { x = 2; } }
Console.WriteLine(Test());
```
<details><summary>Answer</summary>

`1`. The return value is evaluated before `finally` runs.
</details>

### 8
```csharp
async Task Run()
{
    Console.Write("A ");
    await Task.Delay(100);
    Console.Write("B ");
}
var t = Run();
Console.Write("C ");
await t;
```
<details><summary>Answer</summary>

`A C B`. The method runs synchronously until the first incomplete `await`.
</details>

### 9
```csharp
Console.WriteLine($"{7 / 2} {-7 / 2} {-7 % 2} {7 / 2.0}");
Console.WriteLine(Math.Round(2.5));
Console.WriteLine(0.1 + 0.2 == 0.3);
Console.WriteLine(0.1m + 0.2m == 0.3m);
```
<details><summary>Answer</summary>

`3 -3 -1 3.5`, then `2` (banker's rounding), `False`, `True`. Use `decimal` for money.
</details>

### 10
```csharp
class A
{
    static A() => Console.Write("static ");
    public A() => Console.Write("instance ");
}
new A(); new A();
```
<details><summary>Answer</summary>

`static instance instance`.
</details>

### 11
```csharp
class Parent { public Parent() => Console.Write("Parent "); }
class Child : Parent { public Child() => Console.Write("Child "); }
new Child();
```
<details><summary>Answer</summary>

`Parent Child`.
</details>

### 12
```csharp
void Change(List<int> list) { list.Add(4); list = new List<int>(); list.Add(5); }
var data = new List<int> { 1 };
Change(data);
Console.WriteLine(string.Join(",", data));
```
<details><summary>Answer</summary>

`1,4`. The reference is passed by value.
</details>

### 13
```csharp
record R(int Id, int[] Tags);
var r1 = new R(1, new[] { 1 });
var r2 = new R(1, new[] { 1 });
var r3 = r1 with { };
Console.WriteLine($"{r1 == r2} {r1 == r3} {ReferenceEquals(r1, r3)}");
```
<details><summary>Answer</summary>

`False True False`. The arrays are compared by reference; `r3` is a shallow copy sharing the same array.
</details>

### 14
```csharp
var seq = Numbers();
Console.Write("start ");
foreach (var n in seq) Console.Write($"got{n} ");

IEnumerable<int> Numbers()
{
    Console.Write("in1 "); yield return 1;
    Console.Write("in2 "); yield return 2;
}
```
<details><summary>Answer</summary>

`start in1 got1 in2 got2`.
</details>

### 15
```csharp
try { await Fail(); }
catch (Exception e) { Console.WriteLine(e.GetType().Name); }

async Task Fail()
{
    var a = Task.FromException(new ArgumentException());
    var b = Task.FromException(new InvalidOperationException());
    await Task.WhenAll(a, b);
}
```
<details><summary>Answer</summary>

`ArgumentException`. `await` rethrows only the first exception, not an `AggregateException`.
</details>
