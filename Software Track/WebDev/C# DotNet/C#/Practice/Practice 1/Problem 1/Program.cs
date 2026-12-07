string name;
int[] marks = new int[3];

Console.WriteLine("Enter Student Name : ");
name = Console.ReadLine();

for(int i = 0; i < 3; i++)
{
    Console.WriteLine($"Enter marks in Subject {i+1} : ");
    marks[i] = Convert.ToInt32(Console.ReadLine());
}

Console.WriteLine($"Student Name : {name}");
Console.WriteLine($"Total Marks : {marks.Sum()}");
Console.WriteLine($"Average : {marks.Average()}");