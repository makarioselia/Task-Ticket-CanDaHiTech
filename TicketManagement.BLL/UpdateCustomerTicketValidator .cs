using FluentValidation;
using TicketManagement.Models;

namespace TicketManagement.BLL
{
    public class UpdateCustomerTicketValidator : AbstractValidator<CustomerTicket>
    {
        public UpdateCustomerTicketValidator()
        {
            Include(new CustomerTicketValidator());

            RuleFor(x => x.TicketID)
                .GreaterThan(0).WithMessage("Ticket ID is required.");

            RuleFor(x => x.Status)
                .NotEmpty().WithMessage("Status is required.");
        }
    }

}
