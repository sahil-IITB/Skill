using System.ComponentModel.DataAnnotations;

namespace MeterInfoApi.DTOs
{
    public class MeterSummaryDto
    {
        [Required]
        public int MeterInfoId {get; set;}

        [Required]
        [MaxLength(10)]
        public string? MeterNumber {get; set;}
        
        [Required]
        [MaxLength(30)]
        public string? Location {get; set;}

        public int TotalCommandCount {get; set;}
        public int CompletedCommandCount {get; set;}
        public int FailedCommandCount {get; set;}
        public DateTime? LastCommandDate {get; set;}
    }
}