string[] students = {"Rahul", "Priya", "Akash", "Sneha", "Kiran"};

foreach(string student in students)
{
    Console.WriteLine(student);
}

Console.WriteLine($"Total Students : {students.Count()}");