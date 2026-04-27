using AutoMapper;
using ProjectName.Application.Messaging;
using ProjectName.Domain.Interfaces;
using ProjectName.Domain.Todos;
using ProjectName.SharedKernel;

namespace ProjectName.Application.Features.Todo.Commands.CreateTodo;

public class CreateTodoCommandHandler(
    ITodoCommandRepository todoCommandRepository,
    IMapper mapper
)
    : ICommandHandler<CreateTodoCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateTodoCommand request, CancellationToken ct)
    {
        var todo = mapper.Map<Domain.Models.Todo>(request);

        todo.Raise(new TodoCreatedDomainEvent(todo.Id));

        var repositoryResult = await todoCommandRepository.Create(todo, ct);

        return !repositoryResult.IsSuccess
            ? Result.Failure<Guid>(repositoryResult.Error)
            : Result.Success(repositoryResult.Value);
    }
}
