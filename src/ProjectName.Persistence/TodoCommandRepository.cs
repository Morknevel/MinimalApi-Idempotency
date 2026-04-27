using ProjectName.Application.Errors;
using ProjectName.Domain.Interfaces;
using ProjectName.Domain.Models;
using ProjectName.Domain.Settings;
using ProjectName.SharedKernel;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace ProjectName.Persistence;

public class TodoCommandRepository(
    IOptions<ConnectionStrings> connectionStrings
) : ITodoCommandRepository
{
    private readonly string _connectionString = connectionStrings.Value.Todo;

    public async Task<Result<Guid>> Create(Todo todo, CancellationToken cancellationToken)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);

            await connection.OpenAsync(cancellationToken);

            await connection.ExecuteAsync(
                @$"INSERT INTO Todos (Id, Name, Status) VALUES (@Id, @Name, 0)",
                new { todo.Id, todo.Name }
            );

            return todo.Id;
        }
        catch (Exception e)
        {
            return Result.Failure<Guid>(DomainErrors.DbError.Error("Todos", e.Message));
        }
    }
}
