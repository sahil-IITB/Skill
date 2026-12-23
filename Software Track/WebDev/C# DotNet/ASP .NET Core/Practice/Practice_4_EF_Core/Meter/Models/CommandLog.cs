using System.ComponentModel.DataAnnotations;

namespace Meter.Models
{
    public class CommandLog
    {
        public int ID {get; set;}
        public int MeterInfoId {get; set;}
        [Required]
        [MaxLength(20)]
        public string? CommandName {get; set;}
        public DateTime ExecutedAt {get; set;}
        [MaxLength(20)]
        public string? Status {get; set;}

        public MeterInfo MeterInfo {get; set;}
    }
}