using FluentValidation;
using TaskManagementAPI.DTOs;

namespace TaskManagementAPI.Validators;

public class TaskCreateDtoValidator : AbstractValidator<TaskCreateDto>
{
    public TaskCreateDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(100);
        RuleFor(x => x.DueDate).GreaterThanOrEqualTo(DateTime.Today);
        RuleFor(x => x.ProjectId).GreaterThan(0);
    }
}

public class TaskUpdateDtoValidator : AbstractValidator<TaskUpdateDto>
{
    public TaskUpdateDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Status).Must(s => new[] { "Pending", "InProgress", "Completed" }.Contains(s))
            .WithMessage("Status must be 'Pending', 'InProgress', or 'Completed'.");
    }
}
