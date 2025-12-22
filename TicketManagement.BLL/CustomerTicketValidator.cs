using FluentValidation;
using TicketManagement.Models;

namespace TicketManagement.BLL
{
    public class CustomerTicketValidator : AbstractValidator<CustomerTicket>
    {
        public CustomerTicketValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full Name is required.");

            RuleFor(x => x.MobileNumber)
                .NotEmpty().WithMessage("Mobile Number is required.")
                .Matches(@"^[0-9+\-\s()]{10,}$")
                .WithMessage("Mobile Number is not valid.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Email is not valid.");

            RuleFor(x => x.IssueTypeID)
                .GreaterThan(0).WithMessage("Please select an Issue Type.");

            RuleFor(x => x.Description)
                .NotEmpty()
                .MinimumLength(10)
                .WithMessage("Description must be at least 10 characters.");

            RuleFor(x => x.Priority)
                .Must(p => p == "Low" || p == "Medium" || p == "High")
                .WithMessage("Priority must be Low, Medium, or High.");
        }
    }

}
