using ProjectName.Application.Features.Todo.Queries.GetTodo;
using ProjectName.Domain.Interfaces;
using ProjectName.Tests.Unit.Fixtures;
using NSubstitute;
using Xunit;

namespace ProjectName.Tests.Unit.Features.Todo.Queries.GetTodo;

[Collection("AutoMapperCollectionFixture")]
public class GetTodoQueryHandlerFixture
{
    public readonly ITodoQueryRepository TodoQueryRepository = Substitute.For<ITodoQueryRepository>();
    public readonly GetTodoQueryHandler GetTodoQueryHandler;

    public GetTodoQueryHandlerFixture(AutoMapperFixture autoMapperFixture)
    {
        GetTodoQueryHandler = new GetTodoQueryHandler(TodoQueryRepository, autoMapperFixture.Mapper);
    }
}
