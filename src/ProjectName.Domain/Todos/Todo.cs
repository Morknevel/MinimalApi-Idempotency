using ProjectName.SharedKernel;

namespace ProjectName.Domain.Models;

public class Todo : Entity
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public TodoStatus Status { get; set; }
}

public enum TodoStatus
{
    New,
    InProgress,
    Done
}
