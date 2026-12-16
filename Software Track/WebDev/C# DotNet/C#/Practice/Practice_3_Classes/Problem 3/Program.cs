Employee e1 = new Employee("EMP1", 1001, 1234.55);
Employee e2 = new Employee("EMP2", 1002, 76324.12);

e1.DisplayDetails();
e2.DisplayDetails();

class Employee
{
    private double _salary;
    public int EmployeeID;
    public string Name {get;set;} = string.Empty;

    public Employee(string Name, int EmployeeID, double salary)
    {
        this.salary = salary;
        this.EmployeeID = EmployeeID;
        this.Name = Name;
    }
    public double salary
    {
        get{return _salary;}
        set{_salary = value;}
    }

    public void DisplayDetails()
    {
        Console.WriteLine($"Employee Name : {this.EmployeeID}\nEmployee ID : {this.EmployeeID}\nSalary : {this.salary}");
    }
}