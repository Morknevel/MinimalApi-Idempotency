using ProjectName.Application.Messaging;

namespace ProjectName.Application.Features.Todo.Commands.CreateTodo;

public record CreateTodoCommand(string Name) : ICommand<Guid>;
