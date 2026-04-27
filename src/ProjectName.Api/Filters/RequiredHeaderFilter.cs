using ProjectName.Api.Constants;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ProjectName.Api.Filters;

public sealed class RequiredHeaderFilter(ILogger<RequiredHeaderFilter> logger)
    : IEndpointFilter
{
    private static readonly HashSet<string> RequiredHeaderNames =
        new(StringComparer.OrdinalIgnoreCase)
        {
            HeaderConstants.CorrelationId
        };

    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        var httpContext = context.HttpContext;

        var hasMissingHeaders =
            !RequiredHeaderNames.IsSubsetOf(httpContext.Request.Headers.Keys);

        if (hasMissingHeaders)
        {
            var missingHeaders = RequiredHeaderNames.Except(
                httpContext.Request.Headers.Keys,
                StringComparer.OrdinalIgnoreCase);

            var csHeaders = string.Join(", ", missingHeaders);

            logger.LogError("Missing headers: {MissingHeaders}", csHeaders);

            return Results.BadRequest($"Missing headers: {csHeaders}");
        }

        return await next(context);
    }
}