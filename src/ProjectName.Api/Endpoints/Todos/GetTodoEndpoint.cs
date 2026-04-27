using ProjectName.Api.Extensions;
using ProjectName.Api.Filters;
using ProjectName.Api.Infrastructure;
using ProjectName.Application.Features.Todo.Queries.GetTodo;
using ProjectName.Application.Messaging;
using ProjectName.SharedKernel;

namespace ProjectName.Api.Endpoints.Todos;

public sealed class GetTodoEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/todos/{id:guid}",
            async (
                Guid id,
                IQueryHandler<GetTodoQuery, TodoResponse> handler,
                CancellationToken ct) =>
            {
                var query = new GetTodoQuery(id);

                Result<TodoResponse> result = await handler.Handle(query, ct);

                return result.Match(Results.Ok, CustomResults.Problem);
            }
        )
        .WithTags(Tags.Todos)
        .AddEndpointFilter<RequiredHeaderFilter>()
        .Produces<TodoResponse>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status422UnprocessableEntity)
        .Produces(StatusCodes.Status500InternalServerError)
        .MapToApiVersion(1.0)
        .WithOpenApi();
    }
}
