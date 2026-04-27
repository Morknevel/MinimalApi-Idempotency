using ProjectName.Domain.Models;
using ProjectName.SharedKernel;

namespace ProjectName.Domain.Interfaces;

public interface ITodoQueryRepository
{
    Task<Result<Todo?>> Get(Guid id, CancellationToken cancellationToken);

    Task<Result<List<Todo>>> GetAll(CancellationToken cancellationToken);
}
