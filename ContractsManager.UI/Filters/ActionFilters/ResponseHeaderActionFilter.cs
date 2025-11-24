using Microsoft.AspNetCore.Mvc.Filters;

namespace CRUDExample.Filters.ActionFilters
{

    /*
    public class ResponseHeaderActionFilter : IActionFilter,IOrderedFilter
    {
        private readonly ILogger<ResponseHeaderActionFilter> _logger;
        private readonly string _key;
    //    private readonly string _value;

    //    public int Order {  get; set; }

    //    public ResponseHeaderActionFilter(ILogger<ResponseHeaderActionFilter> logger,string key,string value,int order) 
    //    {
    //        _logger = logger; 
    //        _key = key;
    //        _value = value;
    //        Order = order;
    //    }


    //    //after
    //    public void OnActionExecuted(ActionExecutedContext context)
    //    {
    //        _logger.LogInformation("{filter}.{method} method", nameof(ResponseHeaderActionFilter), nameof(OnActionExecuted));
    //    }

    //    //before
    //    public void OnActionExecuting(ActionExecutingContext context)
    //    {
    //        _logger.LogInformation("{filter}.{method} method", nameof(ResponseHeaderActionFilter), nameof(OnActionExecuting));

    //        context.HttpContext.Response.Headers[_key] = _value;
    //    }
        }
    */



    /*truned this into attribute filter
    //public class ResponseHeaderActionFilter : IAsyncActionFilter, IOrderedFilter
    //{
    //    private readonly ILogger<ResponseHeaderActionFilter> _logger;
    //    private readonly string _key;
    //    private readonly string _value;

    //    public int Order { get; set; }

    //    public ResponseHeaderActionFilter(ILogger<ResponseHeaderActionFilter> logger, string key, string value, int order)
    //    {
    //        _logger = logger;
    //        _key = key;
    //        _value = value;
    //        Order = order;
    //    }

    //    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    //    {
    //        //before action
    //        _logger.LogInformation("{filter}.{method} before method", nameof(ResponseHeaderActionFilter), nameof(OnActionExecutionAsync));

    //        context.HttpContext.Response.Headers[_key] = _value;

    //        await next();//calls the subsequent filter ro action method

    //        //after action
    //        _logger.LogInformation("{filter}.{method} after method", nameof(ResponseHeaderActionFilter), nameof(OnActionExecutionAsync));
    //    }
        }
    */

    /* turned this into attribute filter (IFilterFactory) which also has DI
    //can not use DI
    public class ResponseHeaderActionFilter : ActionFilterAttribute
    {
       
        private readonly string _key;
        private readonly string _value;

       

        public ResponseHeaderActionFilter( string key, string value, int order)
        {
            
            _key = key;
            _value = value;
            Order = order;
        }

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            //before action
            

            context.HttpContext.Response.Headers[_key] = _value;

            await next();//calls the subsequent filter ro action method

            //after action
            
        }
    }
    */


    public class ResponsHeaderFilterFactoryAttribute : Attribute, IFilterFactory
    {
        public bool IsReusable => false;

        private readonly string _key;
        private readonly string _value;

        public int Order { get; set; }

        public ResponsHeaderFilterFactoryAttribute(string key, string value, int order)
        {
            _key = key;
            _value = value;
            Order = order;
        }
        //controller => filterfactory => filter
        public IFilterMetadata CreateInstance(IServiceProvider serviceProvider)
        {
            //return filter object
            var filter = serviceProvider.GetRequiredService<ResponseHeaderActionFilter>();
            filter.Key = _key;
            filter.Value = _value;
            filter.Order = Order;
            return filter;
        }
    }

    public class ResponseHeaderActionFilter : IAsyncActionFilter,IOrderedFilter
    {
        private readonly ILogger<ResponseHeaderActionFilter> _logger;
        public string Key {  get; set; }
        public  string Value { get; set; }
        public int Order { get; set; }


        public ResponseHeaderActionFilter(ILogger<ResponseHeaderActionFilter> logger)
        {
            _logger = logger;
          
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            //before action
            _logger.LogInformation("{filter}.{method} before method", nameof(ResponseHeaderActionFilter), nameof(OnActionExecutionAsync));

            context.HttpContext.Response.Headers[Key] = Value;

            await next();//calls the subsequent filter ro action method
            _logger.LogInformation("{filter}.{method} after method", nameof(ResponseHeaderActionFilter), nameof(OnActionExecutionAsync));
            //after action

        }
    }

}
