using FluentValidation;
using SimpleTaskManager.Repository.Models;

namespace SimpleTaskManager.Application.Validators;

public class TaskRegisterValidator : AbstractValidator<TaskRegister>
{
    public TaskRegisterValidator()
    {
        RuleFor(register => register.Name).NotEmpty().MaximumLength(100);

        RuleFor(register => register.Description).NotEmpty().MaximumLength(500);

        RuleFor(register => register.DueDate).GreaterThanOrEqualTo(DateTime.Now.AddHours(1));

        RuleFor(register => register.Priority).IsEnumName(typeof(Enums.TaskPriority));

        RuleFor(register => register.Status).IsEnumName(typeof(Enums.TaskStatus));
    }
}
