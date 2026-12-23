using System.ComponentModel.DataAnnotations;
using MeterInfoApi.Enums;

namespace MeterInfoApi.DTOs
{
    public class AddMeterDto
    {
        [MaxLength(10)]
        public string? MeterNumber {get; set;}
        [MaxLength(30)]
        public string? Location {get; set;}
        public MeterStatus Status {get; set;}
    }
}