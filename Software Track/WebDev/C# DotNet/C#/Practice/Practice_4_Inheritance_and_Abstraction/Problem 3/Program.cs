Student s1 = new Student("Sahil", 24, "xyz", 1001, "Electrical", 92);
Console.WriteLine(s1.Name);
Console.WriteLine(s1.Age);
Console.WriteLine(s1.Address);
Console.WriteLine(s1.RegisterNumber);
Console.WriteLine(s1.Course);
Console.WriteLine(s1.Marks);



class Person
{
    public string Name {get; set;} = string.Empty;
    public int Age {get;set;} 
    public string Address{get;set;} = string.Empty;

    public Person(string Name, int Age, string Address)
    {
        this.Name = Name;
        this.Age = Age;
        this.Address = Address;
    }
}

class Student : Person
{
    public int RegisterNumber{get;set;}
    public string Course {get; set;} = string.Empty;
    public int Marks {get;set;}

    public Student(string Name, int Age, string Address, int RegisterNumber, string Course, int Marks) : base (Name, Age, Address)
    {
        this.RegisterNumber = RegisterNumber;
        this.Course = Course;
        this.Marks = Marks;
    }
}