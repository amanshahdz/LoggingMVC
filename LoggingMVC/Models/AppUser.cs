namespace LoggingMVC.Models
{
    public class AppUser
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "User";
        public ICollection<RequestLog> requestLogs { get; set; }=new List<RequestLog>();

    }
}
