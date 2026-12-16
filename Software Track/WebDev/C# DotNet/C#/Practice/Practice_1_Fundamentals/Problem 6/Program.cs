Console.Write("Enter Name : ");
string empName = Console.ReadLine();

Console.WriteLine("1.Developer  Rs. 30000\n2.Tester Rs. 25000\n3.Manager = Rs. 45000\nIntern = Rs. 12000");
Console.Write("Enter Designation : ");
int empDesignation = Convert.ToInt32(Console.ReadLine());

Designation designation = empDesignation switch
{
    1 => Designation.Developer,
    2 => Designation.Tester,
    3 => Designation.Manager,
    4 => Designation.Intern,
    _ => throw new ArgumentException("Enter Valid Designation")
};

const double bonus = 0.1;

Console.WriteLine($"Basic salary Rs. {(double)designation}\nBonus : {(double)designation * bonus}\nTotal salary : {(double)designation * (1 + bonus)}");



enum Designation
{
    Developer = 30000,
    Tester = 25000,
    Manager = 45000,
    Intern = 12000
}