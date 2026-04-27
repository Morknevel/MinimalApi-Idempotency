using ProjectName.Domain.Models;
using ProjectName.SharedKernel;

namespace ProjectName.Domain.Interfaces;

public interface ITodoCommandRepository
{
    Task<Result<Guid>> Create(Todo todo, CancellationToken cancellationToken);
}
