using ProjectName.Application.Errors;
using ProjectName.Application.Features.Todo.Queries.GetTodo;
using ProjectName.Domain.Interfaces;
using ProjectName.Domain.Models;
using ProjectName.SharedKernel;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace ProjectName.Tests.Unit.Features.Todo.Queries.GetTodo;

[Collection("AutoMapperCollectionFixture")]
public class GetTodoQueryHandlerTests : IClassFixture<GetTodoQueryHandlerFixture>
{
    private readonly ITodoQueryRepository _todoQueryRepository;
    private readonly GetTodoQueryHandler _handler;

    public GetTodoQueryHandlerTests(
        GetTodoQueryHandlerFixture getTodoListQueryHandlerFixture
    )
    {
        _todoQueryRepository = getTodoListQueryHandlerFixture.TodoQueryRepository;
        _handler = getTodoListQueryHandlerFixture.GetTodoQueryHandler;
    }

    [Theory]
    [ClassData(typeof(GetTodoQueryHandlerTheoryData))]
    [Trait("Category", "Todo Query")]
    public async Task Get_ShouldReturnGetTodoDto_WhenTodoExists(Guid id)
    {
        // Arrange
        var todo = new Domain.Models.Todo
        {
            Id = id,
            Name = "Test",
            Status = TodoStatus.New
        };
        var query = new GetTodoQuery(id);

        _todoQueryRepository.Get(id, Arg.Any<CancellationToken>()).Returns(todo);
        var expectedResult = new TodoResponse(todo.Name, todo.Status);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEquivalentTo(expectedResult);
    }

    [Fact]
    [Trait("Category", "Todo Query")]
    public async Task Get_ShouldReturnNotFound_WhenTodoDoNotExist()
    {
        // Arrange
        var todo = new Domain.Models.Todo
        {
            Id = Guid.NewGuid(),
            Name = "Test",
            Status = TodoStatus.New
        };
        var query = new GetTodoQuery(todo.Id);

        _todoQueryRepository
            .Get(Arg.Any<Guid>(), CancellationToken.None)
            .Returns(Result.Success(null as Domain.Models.Todo));
        var expectedResult = Result.Failure<TodoResponse>(DomainErrors.Todo.NotFound(todo.Id));

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(expectedResult.Error);
    }
}
