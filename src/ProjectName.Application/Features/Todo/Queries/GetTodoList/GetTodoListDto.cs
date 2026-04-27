using ProjectName.Domain.Models;

namespace ProjectName.Application.Features.Todo.Queries.GetTodoList;

public record GetTodoListDto(string Name, TodoStatus Status);
