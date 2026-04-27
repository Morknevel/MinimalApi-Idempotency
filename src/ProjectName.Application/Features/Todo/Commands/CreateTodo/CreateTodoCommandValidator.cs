using ProjectName.Application.Errors;
using FluentValidation;

namespace ProjectName.Application.Features.Todo.Commands.CreateTodo;

public class CreateTodoCommandValidator : AbstractValidator<CreateTodoCommand>
{
    public CreateTodoCommandValidator()
    {
        RuleFor(element => element.Name)
            .MaximumLength(10)
            .WithMessage(DomainErrors.Todo.NameIsTooLong.Description);
    }
}
