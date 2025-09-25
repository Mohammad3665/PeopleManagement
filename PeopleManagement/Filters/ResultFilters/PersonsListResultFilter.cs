using Microsoft.AspNetCore.Mvc.Filters;

namespace PeopleManagement.Filters.ResultFilters
{
    public class PersonsListResultFilter : IAsyncResultFilter, IOrderedFilter
    {
        private readonly ILogger<PersonsListResultFilter> _logger;
        public PersonsListResultFilter(ILogger<PersonsListResultFilter> logger)
        {
            _logger = logger;
        }
        public int Order => throw new NotImplementedException();

        public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
        {
            _logger.LogInformation("{FilterName}.{MethodName} method - before", nameof(PersonsListResultFilter), nameof(OnResultExecutionAsync));
            context.HttpContext.Response.Headers["Last-Modified"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm");

            await next();

            _logger.LogInformation("{FilterName}.{MethodName} method - after", nameof(PersonsListResultFilter), nameof(OnResultExecutionAsync));
        }
    }
}
