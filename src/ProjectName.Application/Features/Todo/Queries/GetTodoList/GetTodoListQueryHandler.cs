using AutoMapper;
using ProjectName.Application.Errors;
using ProjectName.Application.Messaging;
using ProjectName.Domain.Interfaces;
using ProjectName.SharedKernel;

namespace ProjectName.Application.Features.Todo.Queries.GetTodoList;

public class GetTodoListQueryHandler(
    ITodoQueryRepository todoQueryRepository,
    IMapper mapper
) : IQueryHandler<GetTodoListQuery, List<GetTodoListDto>>
{
    public async Task<Result<List<GetTodoListDto>>> Handle(
        GetTodoListQuery request,
        CancellationToken ct
    )
    {
        // get repository result
        var repositoryResult = await todoQueryRepository.GetAll(ct);

        if (repositoryResult.IsFailure)
        {
            return Result.Failure<List<GetTodoListDto>>(repositoryResult.Error);
        }

        // check if list is empty
        if (repositoryResult.Value.Count is 0)
        {
            return Result.Failure<List<GetTodoListDto>>(DomainErrors.Todo.ListEmpty);
        }

        // map domain model to dto
        var dto = mapper.Map<List<GetTodoListDto>>(repositoryResult.Value);

        return Result.Success(dto);
    }
}
