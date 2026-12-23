using System.ComponentModel.DataAnnotations;
using MeterInfoApi.Enums;

namespace MeterInfoApi.DTOs
{
    public class AddLogDto
    {
        public int MeterInfoId {get; set;}
        [Required]
        public string? Command {get; set;}
        [Required]
        [EnumDataType(typeof(CommandStatus))]
        public CommandStatus Status {get; set;}
    }
}