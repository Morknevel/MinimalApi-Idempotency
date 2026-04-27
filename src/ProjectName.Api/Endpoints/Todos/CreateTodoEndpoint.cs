using ProjectName.Api.Extensions;
using ProjectName.Api.Filters;
using ProjectName.Api.Infrastructure;
using ProjectName.Application.Features.Todo.Commands.CreateTodo;
using ProjectName.Application.Messaging;
using ProjectName.SharedKernel;
using Microsoft.AspNetCore.Hosting.Server;

namespace ProjectName.Api.Endpoints.Todos;

public sealed class CreateTodoEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/todos",
            async (
                CreateTodoCommand command,
                ICommandHandler<CreateTodoCommand, Guid> handler,
                CancellationToken cancellationToken) =>
            {
               var result = await handler.Handle(command, cancellationToken);

                return result.Match(Results.Ok, CustomResults.Problem);
            }
        )
        .WithTags(Tags.Todos)
        .AddEndpointFilter<RequiredHeaderFilter>()
        .Produces<Guid>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status422UnprocessableEntity)
        .Produces(StatusCodes.Status500InternalServerError)
        .MapToApiVersion(1.0)
        .WithOpenApi();
    }
}

