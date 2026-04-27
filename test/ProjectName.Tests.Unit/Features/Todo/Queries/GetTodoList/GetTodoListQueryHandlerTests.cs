using ProjectName.Application.Errors;
using ProjectName.Application.Features.Todo.Queries.GetTodo;
using ProjectName.Application.Features.Todo.Queries.GetTodoList;
using ProjectName.Domain.Interfaces;
using ProjectName.Domain.Models;
using ProjectName.SharedKernel;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace ProjectName.Tests.Unit.Features.Todo.Queries.GetTodoList;

[Collection("AutoMapperCollectionFixture")]
public class GetTodoListQueryHandlerTests : IClassFixture<GetTodoListQueryHandlerFixture>
{
    private readonly ITodoQueryRepository _todoQueryRepository;
    private readonly GetTodoListQueryHandler _handler;

    public GetTodoListQueryHandlerTests(
        GetTodoListQueryHandlerFixture getTodoListQueryHandlerFixture
    )
    {
        _todoQueryRepository = getTodoListQueryHandlerFixture.TodoQueryRepository;
        _handler = getTodoListQueryHandlerFixture.GetTodoListQueryHandler;
    }

    [Fact]
    [Trait("Category", "Todo Query")]
    public async Task GetTodoList_ShouldReturnListOfGetTodoDto_WhenTodosExists()
    {
        // Arrange
        var todos = new List<Domain.Models.Todo>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Test",
                Status = TodoStatus.New
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Test2",
                Status = TodoStatus.New
            }
        };
        var query = new GetTodoListQuery();

        _todoQueryRepository.GetAll(Arg.Any<CancellationToken>()).Returns(todos);
        var expectedResult = Result.Success(new List<TodoResponse>
        {
            new(todos[0].Name, todos[0].Status),
            new(todos[1].Name, todos[1].Status)
        });

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEquivalentTo(expectedResult.Value);
    }

    [Fact]
    [Trait("Category", "Todo Query")]
    public async Task GetTodoList_ShouldReturnEmptyListResult_WhenTodosDoNotExist()
    {
        // Arrange
        var todos = new List<Domain.Models.Todo>();
        var query = new GetTodoListQuery();

        _todoQueryRepository.GetAll(CancellationToken.None).Returns(todos);
        var expectedResult = Result.Failure<List<TodoResponse>>(DomainErrors.Todo.ListEmpty);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(expectedResult.Error);
    }
}
