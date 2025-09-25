using Microsoft.AspNetCore.Mvc.Filters;

namespace PeopleManagement.Filters.ResultFilters
{
    public class PersonAlwaysRunResultFilter : IAlwaysRunResultFilter
    {
        public void OnResultExecuting(ResultExecutingContext context)
        {
            throw new NotImplementedException();
        }
        public void OnResultExecuted(ResultExecutedContext context)
        {
            throw new NotImplementedException();
        }

    }
}
