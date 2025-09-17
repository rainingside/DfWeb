using Microsoft.AspNetCore.Mvc.Filters;
using SleetConfig.Models.RequestResponse;
using SleetConfig.Server.Helper.HttpContextConfig;

namespace SleetConfig.Server.Filters;

public class MyActionFilter : IAsyncActionFilter
{
    private readonly ILogger _logger;

    public MyActionFilter(ILogger<MyActionFilter> logger)
    {
        _logger = logger;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var parmRequest = context.ActionDescriptor.Parameters.FirstOrDefault(p => p.ParameterType.IsAssignableTo(typeof(Request)));
        if(parmRequest != null)
        {
            var requestObj = context.ActionArguments.FirstOrDefault(p => p.Key == parmRequest.Name).Value;
            if(requestObj != null && requestObj is Request)
            {
                var requestModel = requestObj as Request;
                if (requestModel != null && context.HttpContext.Items.ContainsKey(HttpContextItemsKey.UserId))
                {
                    requestModel.UserId = Convert.ToInt32(context.HttpContext.Items[HttpContextItemsKey.UserId]);
                }
            }
        }

        await next.Invoke();
    }
}
