using ProjectName.Application.Features.Todo.Queries.GetTodoList;
using ProjectName.Domain.Interfaces;
using ProjectName.Tests.Unit.Fixtures;
using NSubstitute;
using Xunit;

namespace ProjectName.Tests.Unit.Features.Todo.Queries.GetTodoList;

[Collection("AutoMapperCollectionFixture")]
public class GetTodoListQueryHandlerFixture
{
    public readonly ITodoQueryRepository TodoQueryRepository = Substitute.For<ITodoQueryRepository>();
    public readonly GetTodoListQueryHandler GetTodoListQueryHandler;

    public GetTodoListQueryHandlerFixture(AutoMapperFixture autoMapperFixture)
    {
        GetTodoListQueryHandler = new GetTodoListQueryHandler(TodoQueryRepository, autoMapperFixture.Mapper);
    }
}
