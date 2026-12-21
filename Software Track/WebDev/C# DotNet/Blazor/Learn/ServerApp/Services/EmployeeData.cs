using ServerApp.Models;

namespace ServerApp.Services
{
    public class EmployeeData
    {
        public static List<Employee> GetEmployees()
        {
            var empList = new List<Employee>
            {
                new Employee
                {
                    ID = 1,
                    Name = "Rahul Sharma",
                    Role = "Software Developer",
                    Department = "IT",
                    Salary = 65000,
                    JoiningDate = new DateTime(2023, 5, 15),
                    IsActive = true
                },
                new Employee
                {
                    ID = 2,
                    Name = "Priya Patel",
                    Role = "HR Manager",
                    Department = "Human Resources",
                    Salary = 75000,
                    JoiningDate = new DateTime(2022, 8, 10),
                    IsActive = true
                },
                new Employee
                {
                    ID = 3,
                    Name = "Amit Kumar",
                    Role = "Financial Analyst",
                    Department = "Finance",
                    Salary = 55000,
                    JoiningDate = new DateTime(2024, 1, 20),
                    IsActive = false
                }
            };

            return empList;
        }
    }
}