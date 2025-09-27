int a = 5;
int b = 6;

Add(a, b);
Add(10, 100);
Add(15616, 15648);
static void Add(int x, int y)
{
    Console.WriteLine($"{x} + {y} = {x + y}");
}

Multiply(a, b);
Multiply(10, 100);
Multiply(15616, 15648);
static void Multiply(int x, int y)
{
    Console.WriteLine($"{x} * {y} = {x * y}");
}

Subtract(a, b);
Subtract(10, 100);
Subtract(15616, 15648);
static void Subtract(int x, int y)
{
    Console.WriteLine($"{x} - {y} = {x - y}");
}

Divide(a, b);
Divide(100, 10); // here I changed the order of the arguments
Divide(15616, 15648);
Divide(12, 3);
static void Divide(int x, int y)
{
    Console.WriteLine($"{x} / {y} = {x / y}");
}

