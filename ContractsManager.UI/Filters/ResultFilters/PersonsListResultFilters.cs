using Microsoft.AspNetCore.Mvc.Filters;

namespace CRUDExample.Filters.ResultFilters
{
    public class PersonsListResultFilters : IAsyncResultFilter
    {
        private readonly ILogger<PersonsListResultFilters> _logger;

        public PersonsListResultFilters(ILogger<PersonsListResultFilters> logger)
        {
            _logger = logger;
        }
        public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
        {
            _logger.LogInformation("{filter}.{method} before",nameof(PersonsListResultFilters), nameof(OnResultExecutionAsync));

            context.HttpContext.Response.Headers["Last-modified-header1"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            await next();
            _logger.LogInformation("{filter}.{method} after", nameof(PersonsListResultFilters), nameof(OnResultExecutionAsync));
            //lectures show this is possible but looks like this is not right , u need to change header before next();
            //context.HttpContext.Response.Headers["Last-modified-header2"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        }
    }
}
