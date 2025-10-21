using FluentValidation;
using ClientReqApi.Application.DTOs;
using ClientReqApi.Domain;


namespace ClientReqApi.Validation;

public class CreateRequestValidator : AbstractValidator<CreateRequestDto>
{
    public CreateRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200).MinimumLength(5)
        .WithMessage("Title mst be between 5 and 200 characters.");
        
        RuleFor(x => x.Description).MaximumLength(1000)
        .WithMessage("Description can be maximum 1000 characters long.");

        RuleFor(x => x.Priority).NotEmpty()
        .IsEnumName(typeof(Priority), caseSensitive: false)
        .WithMessage("Priority must be one of values: Low, Medium, High.");
        
        RuleFor(x => x.Category).MaximumLength(100)
        .WithMessage("Category can be maximum 100 characters long.");
    }
}

public class UpdateRequestValidator : AbstractValidator<UpdateRequestDto>
{

    public UpdateRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200).MinimumLength(5)
        .WithMessage("Title mst be between 5 and 200 characters.");
        
        RuleFor(x => x.Description).MaximumLength(1000)
        .WithMessage("Description can be maximum 1000 characters long.");

        RuleFor(x => x.Priority).NotEmpty()
        .IsEnumName(typeof(Priority), caseSensitive: false)
        .WithMessage("Priority must be one of values: Low, Medium, High.");
        
        RuleFor(x => x.Category).MaximumLength(100)
        .WithMessage("Category can be maximum 100 characters long.");

    }
}