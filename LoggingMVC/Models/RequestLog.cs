namespace LoggingMVC.Models
{
    public class RequestLog
    {
        public int Id { get; set; }
        public string Method { get; set; }
        public string Path { get; set; }
        public string? QueryString { get; set; }
        public DateTime TimeStamp { get; set; }
        public int? AppUserID { get; set; }
        public string? UserName { get; set; }
        public string? Role { get; set; }
        public AppUser? AppUser { get; set; }
    }
}
