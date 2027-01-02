using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace UnitTests.Helper;

public sealed class DtoValidator : IDisposable
{
    private readonly ServiceProvider _services;
    private readonly IObjectModelValidator _validator;

    public DtoValidator()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddControllers();

        _services = services.BuildServiceProvider();
        _validator = _services.GetRequiredService<IObjectModelValidator>();
    }

    public ModelStateDictionary Validate(object dto)
    {
        var httpContext = new DefaultHttpContext
        {
            RequestServices = _services
        };
        var actionContext = new ActionContext(
            httpContext, new RouteData(), new ActionDescriptor());

        _validator.Validate(actionContext, null, string.Empty, dto);

        return actionContext.ModelState;
    }

    public void Dispose() => _services.Dispose();
}
