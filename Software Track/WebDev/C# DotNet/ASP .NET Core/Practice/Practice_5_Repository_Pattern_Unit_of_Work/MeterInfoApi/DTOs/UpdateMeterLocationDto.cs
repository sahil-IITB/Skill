using System.ComponentModel.DataAnnotations;

namespace MeterInfoApi.DTOs
{
    public class UpdateMeterLocationDto
    {
        [MaxLength(30)]
        public string? Location {get; set;}
    }
}