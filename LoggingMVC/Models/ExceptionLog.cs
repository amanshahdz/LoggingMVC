namespace LoggingMVC.Models
{
    public class ExceptionLog
    {
        public int Id { get; set; }
        public string Message { get; set; }
        public string? StackTrace { get; set; }
        public DateTime TimeStamp { get; set; }
        public string? Path { get; set; }
    }
}
