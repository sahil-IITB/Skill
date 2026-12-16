FullTimeEmployee fullTimeEmployee = new FullTimeEmployee("Sahil", 101, 100000.0);
PartTimeEmployee partTimeEmployee = new PartTimeEmployee("ABC", 202, 3, 1440.0);

Console.WriteLine(fullTimeEmployee.Name);
Console.WriteLine(fullTimeEmployee.EmployeeID);
Console.WriteLine(fullTimeEmployee.MonthlySalary);
Console.WriteLine(fullTimeEmployee.CalculateSalary());

Console.WriteLine("==========================");

Console.WriteLine(partTimeEmployee.Name);
Console.WriteLine(partTimeEmployee.EmployeeID);
Console.WriteLine(partTimeEmployee.HoursWorked);
Console.WriteLine(partTimeEmployee.HourlyRate);
Console.WriteLine(partTimeEmployee.CalculateSalary());

abstract class Employee
{
    public string Name {get; set;} = string.Empty;
    public int EmployeeID {get; set;}

    public Employee(string Name, int EmployeeID)
    {
        this.Name = Name;
        this.EmployeeID = EmployeeID;
    }

    public abstract double CalculateSalary();
}

class FullTimeEmployee : Employee
{
    public double MonthlySalary {get; set;}

    public FullTimeEmployee(string Name, int EmployeeID, double MonthlySalary) : base (Name, EmployeeID)
    {
        this.MonthlySalary = MonthlySalary;
    }

    public override double CalculateSalary()
    {
        return this.MonthlySalary;
    }
}

class PartTimeEmployee : Employee
{
    public int HoursWorked {get; set;}
    public double HourlyRate {get; set;}

    public PartTimeEmployee(string Name, int EmployeeID, int HoursWorked, double HourlyRate) : base (Name, EmployeeID)
    {
        this.HoursWorked = HoursWorked;
        this.HourlyRate = HourlyRate;
    }

    public override double CalculateSalary()
    {
        return this.HoursWorked * this.HourlyRate;
    }
}