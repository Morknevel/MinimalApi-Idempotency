using ProjectName.Api.Extensions;
using ProjectName.Api.Filters;
using ProjectName.Api.Infrastructure;
using ProjectName.Application.Features.Todo.Queries.GetTodoList;
using ProjectName.Application.Messaging;
using Microsoft.AspNetCore.Hosting.Server;

namespace ProjectName.Api.Endpoints.Todos;

public sealed class GetTodoListEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/todos",
            async (
                IQueryHandler<GetTodoListQuery, List<GetTodoListDto>> handler,
                CancellationToken ct) =>
            {
                var query = new GetTodoListQuery();

                var result = await handler.Handle(query, ct);

                return result.Match(Results.Ok, CustomResults.Problem);
            }
        )
        .WithTags(Tags.Todos)
        .AddEndpointFilter<RequiredHeaderFilter>()
        .Produces<List<GetTodoListDto>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status422UnprocessableEntity)
        .Produces(StatusCodes.Status500InternalServerError)
        .MapToApiVersion(1.0)
        .WithOpenApi();
    }
}
