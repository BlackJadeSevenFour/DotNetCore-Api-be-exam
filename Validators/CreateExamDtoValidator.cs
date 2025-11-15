using FluentValidation;
using SpringExam.Dtos;

namespace SpringExam.Validators
{
    /// <summary>
    /// Validator for CreateExamDto
    /// </summary>
    public class CreateExamDtoValidator : AbstractValidator<CreateExamDto>
    {
        public CreateExamDtoValidator()
        {
            RuleFor(x => x.Question)
                .NotEmpty().WithMessage("Question is required")
                .MaximumLength(500).WithMessage("Question must not exceed 500 characters");

            RuleFor(x => x.Option1)
                .NotEmpty().WithMessage("Option 1 is required")
                .MaximumLength(200).WithMessage("Option 1 must not exceed 200 characters");

            RuleFor(x => x.Option2)
                .NotEmpty().WithMessage("Option 2 is required")
                .MaximumLength(200).WithMessage("Option 2 must not exceed 200 characters");

            RuleFor(x => x.Option3)
                .NotEmpty().WithMessage("Option 3 is required")
                .MaximumLength(200).WithMessage("Option 3 must not exceed 200 characters");

            RuleFor(x => x.Option4)
                .NotEmpty().WithMessage("Option 4 is required")
                .MaximumLength(200).WithMessage("Option 4 must not exceed 200 characters");
        }
    }
}
