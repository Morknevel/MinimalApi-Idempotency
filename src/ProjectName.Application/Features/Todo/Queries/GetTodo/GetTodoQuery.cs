using ProjectName.Application.Messaging;

namespace ProjectName.Application.Features.Todo.Queries.GetTodo;

public record GetTodoQuery(Guid Id) : IQuery<TodoResponse>;
