Student s1 = new Student("A", 101, "Energy");
Student s2 = new Student("B", 102, "Maths");
Student s3 = new Student("C", 103, "HR");

s1.DisplayDetails();
s2.DisplayDetails();
s3.DisplayDetails();


class Student
{
    public string Name {get; set;} = string.Empty;
    public int RegisterNumber {get; set;}
    public string Department {get; set;} = string.Empty;

    public Student(string Name, int RegisterNumber, string Department)
    {
        this.Department = Department;
        this.Name = Name;
        this.RegisterNumber = RegisterNumber;
    }

    public void DisplayDetails()
    {
        Console.WriteLine($"Name : {this.Name}\nRegister Number : {this.RegisterNumber}\nDepartment : {this.Department}");
    }
}


