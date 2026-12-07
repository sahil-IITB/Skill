// double add(int a, int b)
// {
//     return a + b;
// }

double add(double a, double b)
{
    return a + b;
}

Console.WriteLine(add(1,2));
Console.WriteLine(add(1.1, 1.2));


double sub(params double[] x)
{
    double diff = 0;
    foreach(double num in x)
    {
        diff =- num;
    }

    return diff;
}

Console.WriteLine(sub(2,1));
Console.WriteLine(sub(2,1,4));
Console.WriteLine(sub(2,1,21,12));