using LoggingMVC.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace LoggingMVC.Filter
{
    public class GlobalExceptionFilter : IExceptionFilter
    {
        private readonly LoggingDbContext _loggingDbContext;
        public GlobalExceptionFilter(LoggingDbContext loggingDbContext)
        {
            _loggingDbContext = loggingDbContext;
        }
        public void OnException(ExceptionContext context)
        {
            var Exception = context.Exception;
            var log = new Models.ExceptionLog
            {
                Message = Exception.Message,
                StackTrace = Exception.StackTrace,
                TimeStamp = DateTime.UtcNow,
                Path = Exception.StackTrace,
            };
            _loggingDbContext.ExceptionLog.Add(log);
            _loggingDbContext.SaveChanges();
            context.Result = new ViewResult
            {
                ViewName= "Error",
            };
            context.ExceptionHandled= true;
        }
    }
}
