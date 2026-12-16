Developer developer = new Developer("Sahil", 101, 12000.0, "C#");
Manager manager = new Manager("ABC", 001, 12331.10, 12);

developer.DisplayDeveloperDetails();
manager.DisplayManagerDetails();


class Employee
{
    public string Name {get; set;} = string.Empty;
    public int ID {get;set;}
    public double Salary {get;set;}

    public Employee(string Name, int ID, double Salary)
    {
        this.Name = Name;
        this.ID = ID;
        this.Salary = Salary;
    }

    public void DisplayEmployeeDetails()
    {
        Console.WriteLine($"Name : {this.Name}\nEmployee ID : {this.ID}\nSalary : {this.Salary}");
    }
}

class Developer : Employee
{
    public string ProgrammingLanguage {get;set;} = string.Empty;

    public Developer(string Name, int ID, double Salary, string ProgrammingLanguage) : base(Name, ID, Salary)
    {
        this.ProgrammingLanguage = ProgrammingLanguage;
    }
    public void DisplayDeveloperDetails()
    {
        DisplayEmployeeDetails();
        Console.WriteLine($"Programming Language : {this.ProgrammingLanguage}");
    }
}

class Manager : Employee
{
    public int TeamSize {get;set;}

    public Manager(string Name, int ID, double Salary, int TeamSize) : base(Name, ID, Salary)
    {
        this.TeamSize = TeamSize;
    }

    public void DisplayManagerDetails()
    {
        DisplayEmployeeDetails();
        Console.WriteLine($"Team Size : {this.TeamSize}");
    }
}