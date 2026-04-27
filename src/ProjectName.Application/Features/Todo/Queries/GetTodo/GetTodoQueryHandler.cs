using AutoMapper;
using ProjectName.Application.Errors;
using ProjectName.Application.Messaging;
using ProjectName.Domain.Interfaces;
using ProjectName.SharedKernel;

namespace ProjectName.Application.Features.Todo.Queries.GetTodo;

public class GetTodoQueryHandler(
    ITodoQueryRepository todoQueryRepository,
    IMapper mapper
) : IQueryHandler<GetTodoQuery, TodoResponse>
{
    public async Task<Result<TodoResponse>> Handle(
        GetTodoQuery query,
        CancellationToken ct
    )
    {
        var repositoryResult = await todoQueryRepository.Get(query.Id, ct);

        if (repositoryResult.IsFailure)
        {
            return Result.Failure<TodoResponse>(repositoryResult.Error);
        }

        if (repositoryResult.Value is null)
        {
            return Result.Failure<TodoResponse>(DomainErrors.Todo.NotFound(query.Id));
        }

        var mappedResult = mapper.Map<TodoResponse>(repositoryResult.Value);

        return Result.Success(mappedResult);
    }
}
