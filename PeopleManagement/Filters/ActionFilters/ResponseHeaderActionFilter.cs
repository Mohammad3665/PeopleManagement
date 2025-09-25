using Microsoft.AspNetCore.Mvc.Filters;
using ServiceContracts.DTO;

namespace PeopleManagement.Filters.ActionFilters
{
    public class ResponseHeaderFilterFactoryAttributte : Attribute, IFilterFactory
    {
        public bool IsReusable => false;
        private string? Key;
        private string? Value;
        private int Order;

        public ResponseHeaderFilterFactoryAttributte(string key, string value, int order)
        {
            Key = key;
            Value = value;
            Order = order;
        }

        public IFilterMetadata CreateInstance(IServiceProvider serviceProvider)
        {
            //return filter object
            var filter = new ResponseHeaderActionFilter(Key, Value, Order);
            return filter;
        }
    }
    public class ResponseHeaderActionFilter : IAsyncActionFilter, IOrderedFilter
    {
        private readonly ILogger<ResponseHeaderActionFilter> _logger;
        private readonly string _key;
        private readonly string _value;
        public int Order { get; }

        public ResponseHeaderActionFilter(string key, string value, int order)
        {
            _key = key;
            _value = value;
            Order = order;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            //before action            
            await next(); //Calls the subsequent filter or action method

            //after action
            context.HttpContext.Response.Headers[_key] = _value;
        }
    }
}
