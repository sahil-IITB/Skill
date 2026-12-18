namespace EmployeeManagement.Controllers;

using EmployeeManagement.Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class EmployeeController : ControllerBase
{
    private static readonly List<Employee> employees = new()
    {
        new Employee { ID = 1, Name = "Rahul Sharma", Department = "IT", Salary = 65000, IsActive = true },
        new Employee { ID = 2, Name = "Priya Patel", Department = "HR", Salary = 45000, IsActive = true },
        new Employee { ID = 3, Name = "Amit Verma", Department = "Finance", Salary = 55000, IsActive = false },
        new Employee { ID = 4, Name = "Sneha Singh", Department = "IT", Salary = 85000, IsActive = true },
        new Employee { ID = 5, Name = "Rohan Das", Department = "Marketing", Salary = 40000, IsActive = false },
        new Employee { ID = 6, Name = "Ananya Rao", Department = "HR", Salary = 52000, IsActive = true },
        new Employee { ID = 7, Name = "Vikram Kumar", Department = "Finance", Salary = 72000, IsActive = true },
        new Employee { ID = 8, Name = "Neha Gupta", Department = "IT", Salary = 95000, IsActive = false }
    };

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(employees);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetEmployee(int id)
    {
        var employee = employees.FirstOrDefault(e => e.ID == id);
        if(employee == null) return NotFound("Employee Not Found");
        return Ok(employee);
    }

    [HttpPost]
    public IActionResult AddEmployee([FromBody] Employee employee)
    {
        employee.ID = employees.Max(e => e.ID) + 1;
        if(string.IsNullOrWhiteSpace(employee.Name)) return BadRequest("Name Cannot be empty");
        if(string.IsNullOrWhiteSpace(employee.Department)) return BadRequest("Department Cannot be empty");

        employees.Add(employee);

        return Created($"/api/employee/{employee.ID}", employee);
    }

    [HttpPut("{id:int}")]
    public IActionResult EditEmployeeDetails([FromRoute]int id, [FromBody] Employee employee)
    {
        var payload = employees.FirstOrDefault(e => e.ID == id);
        if(payload == null) return NotFound("Employee Not found");
        if(string.IsNullOrWhiteSpace(employee.Name)) return BadRequest("Name Cannot be empty");
        if(string.IsNullOrWhiteSpace(employee.Department)) return BadRequest("Department Cannot be empty");
        
        payload.Name = employee.Name;
        payload.Department = employee.Department;
        payload.Salary = employee.Salary;
        payload.IsActive = employee.IsActive;

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public IActionResult DeleteEmployee([FromRoute]int id)
    {
        var employee = employees.FirstOrDefault(e => e.ID == id);
        if(employee == null) return NotFound("Employee does not exist");
        employees.Remove(employee);

        return NoContent();
    }
}