using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using TicketManagement.DAL;
using TicketManagement.Models;

namespace TicketManagement.BLL
{
    public class TicketBLL
    {
        private readonly TicketDAL _ticketDAL;
        private readonly IValidator<CustomerTicket> _createValidator;
        private readonly IValidator<CustomerTicket> _updateValidator;

        public TicketBLL(
            TicketDAL ticketDAL,
            IValidator<CustomerTicket> createValidator,
            IValidator<CustomerTicket> updateValidator)
        {
            _ticketDAL = ticketDAL;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        // ✅ Create Ticket
        public (int TicketID, List<string> ValidationErrors) CreateTicket(CustomerTicket ticket)
        {
            var result = _createValidator.Validate(ticket);

            if (!result.IsValid)
            {
                return (-1, result.Errors.Select(e => e.ErrorMessage).ToList());
            }

            ticket.Status = "Open";

            try
            {
                int ticketId = _ticketDAL.InsertTicket(ticket);
                return (ticketId, new List<string>());
            }
            catch (Exception ex)
            {
                return (-1, new List<string>
                {
                    $"An error occurred while creating the ticket: {ex.Message}"
                });
            }
        }

        // ✅ Update Ticket
        public (bool Success, List<string> ValidationErrors) UpdateTicket(CustomerTicket ticket)
        {
            var result = _updateValidator.Validate(ticket);

            if (!result.IsValid)
            {
                return (false, result.Errors.Select(e => e.ErrorMessage).ToList());
            }

            try
            {
                _ticketDAL.UpdateTicket(ticket);
                return (true, new List<string>());
            }
            catch (Exception ex)
            {
                return (false, new List<string>
                {
                    $"An error occurred while updating the ticket: {ex.Message}"
                });
            }
        }

        // ✅ Read Operations
        public List<CustomerTicket> GetAllTickets(int? issueTypeId = null, string priority = null, string status = null)
        {
            try
            {
                return _ticketDAL.GetAllTickets(issueTypeId, priority, status);
            }
            catch
            {
                return new List<CustomerTicket>();
            }
        }

        public CustomerTicket GetTicketById(int ticketId)
        {
            try
            {
                return _ticketDAL.GetTicketById(ticketId);
            }
            catch
            {
                return null;
            }
        }

        public List<IssueType> GetAllIssueTypes()
        {
            try
            {
                return _ticketDAL.GetAllIssueTypes();
            }
            catch
            {
                return new List<IssueType>();
            }
        }

        public List<TicketStatusCount> GetTicketCountsByStatus()
        {
            try
            {
                return _ticketDAL.GetTicketCountsByStatus();
            }
            catch
            {
                return new List<TicketStatusCount>();
            }
        }

        // ✅ Dropdown helpers
        public List<string> GetPriorityOptions()
        {
            return new List<string> { "Low", "Medium", "High" };
        }

        public List<string> GetStatusOptions()
        {
            return new List<string> { "Open", "In Progress", "Resolved", "Closed" };
        }
    }
}