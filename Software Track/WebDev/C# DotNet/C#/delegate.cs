int Add(int a, int b)
{
    return a + b;
}

Operation op = Add;
Console.WriteLine(op(10,20));


Func<int, int, int> add = (a,b) => a+b;
Console.WriteLine(add(1,2));

Action<string> print = message => Console.WriteLine("Message");
print("asd");
Predicate<int> isEven = n => n % 2 == 0;
Console.WriteLine(isEven(2));

delegate int Operation(int a, int b);