using ProjectName.Application.Features.Todo.Commands.CreateTodo;
using ProjectName.Domain.Interfaces;
using ProjectName.Tests.Unit.Fixtures;
using NSubstitute;
using Xunit;

namespace ProjectName.Tests.Unit.Features.Todo.Commands.CreateTodo;

[Collection("AutoMapperCollectionFixture")]
public class CreateTodoCommandHandlerFixture
{
    public readonly ITodoCommandRepository TodoCommandRepository = Substitute.For<ITodoCommandRepository>();
    public readonly CreateTodoCommandHandler CreateTodoCommandHandler;
    public readonly CreateTodoCommandValidator Validator;

    public CreateTodoCommandHandlerFixture(AutoMapperFixture autoMapperFixture)
    {
        CreateTodoCommandHandler = new CreateTodoCommandHandler(TodoCommandRepository, autoMapperFixture.Mapper);

        Validator = new CreateTodoCommandValidator();
    }
}
