using LoggingMVC.Data;

namespace LoggingMVC.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _requestDelegate;
        public RequestLoggingMiddleware(RequestDelegate requestDelegate )
        {
            _requestDelegate = requestDelegate;
        }

        public async Task InvokeAsync(HttpContext httpContext,LoggingDbContext loggingDbContext)
        {
            int? UserID = httpContext.Session.GetInt32("UserID");
            string? UserName = httpContext.Session.GetString("UserName");
            string? Role = httpContext.Session.GetString("Role");
            var log = new Models.RequestLog
            {
                Method = httpContext.Request.Method,
                Path = httpContext.Request.Path,
                QueryString = httpContext.Request.QueryString.ToString(),
                TimeStamp = DateTime.UtcNow,
                AppUserID = UserID,
                UserName=UserName,
                Role=Role
            };
            loggingDbContext.RequestLog.Add(log);
            await loggingDbContext.SaveChangesAsync();
            await _requestDelegate(httpContext);
        } 
    }
}
