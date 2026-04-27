using ProjectName.Domain.Models;

namespace ProjectName.Application.Features.Todo.Queries.GetTodo;

public record TodoResponse(string Name, TodoStatus Status);
