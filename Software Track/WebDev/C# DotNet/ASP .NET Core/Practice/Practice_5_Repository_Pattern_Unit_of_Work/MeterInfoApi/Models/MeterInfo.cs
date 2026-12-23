using System.ComponentModel.DataAnnotations;
using MeterInfoApi.Enums;

namespace MeterInfoApi.Models
{
    public class MeterInfo
    {
        public int ID {get; set;}
        [MaxLength(10)]
        public string? MeterNumber {get; set;}
        [MaxLength(30)]
        public string? Location {get; set;}
        public MeterStatus Status {get; set;}

        public ICollection<CommandLog> CommandLogs = new List<CommandLog>();
    }
}