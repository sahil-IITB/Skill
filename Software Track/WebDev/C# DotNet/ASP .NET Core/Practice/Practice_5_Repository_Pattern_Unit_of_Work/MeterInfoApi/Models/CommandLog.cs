using MeterInfoApi.Enums;

namespace MeterInfoApi.Models
{
    public class CommandLog
    {
        public int ID {get; set;}
        public int MeterInfoId {get; set;}
        public string? Command {get; set;}
        public CommandStatus Status {get; set;}
        public DateTime CreatedAt {get; set;}

        public MeterInfo MeterInfo {get; set;}
    }
}