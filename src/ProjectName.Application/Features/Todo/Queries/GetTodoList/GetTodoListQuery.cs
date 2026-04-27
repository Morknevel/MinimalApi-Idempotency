using ProjectName.Application.Messaging;

namespace ProjectName.Application.Features.Todo.Queries.GetTodoList;

public record GetTodoListQuery : IQuery<List<GetTodoListDto>>;
