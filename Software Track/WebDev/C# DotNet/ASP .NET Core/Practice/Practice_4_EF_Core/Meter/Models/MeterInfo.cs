using System.ComponentModel.DataAnnotations;

namespace Meter.Models
{
    public class MeterInfo
    {
        public int ID{get; set;}
        [Required]
        public string? SerialNumber {get; set;}
        public decimal CurrentReading {get; set;}
        public DateTime CreatedAt {get; set;}
        public DateTime InstallationDate {get;set;}
        public string? Location {get; set;}
        public bool IsActive {get; set;}
        public ICollection<CommandLog> CommandLogs {get; set;} = new List<CommandLog>();
    }
}