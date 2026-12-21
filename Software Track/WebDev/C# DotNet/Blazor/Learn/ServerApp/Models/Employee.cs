namespace ServerApp.Models
{
    public class Employee
    {
        public int ID {get; set;}
        public string? Name {get; set;}
        public string? Role {get; set;}
        public string? Department{get; set;}
        public double Salary {get; set;}
        public DateTime JoiningDate {get; set;}
        public bool IsActive {get; set;}        
    }
}