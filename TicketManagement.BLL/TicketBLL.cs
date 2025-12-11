using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TicketManagement.DAL;
using TicketManagement.Models;
using Microsoft.Extensions.Configuration;

namespace TicketManagement.BLL
{
    public class TicketBLL
    {
        private readonly TicketDAL _ticketDAL;

        public TicketBLL(TicketDAL ticketDAL)
        {
            _ticketDAL = ticketDAL;
        }

        // Create new ticket with validation
        public (int TicketID, List<string> ValidationErrors) CreateTicket(CustomerTicket ticket)
        {
            var validationErrors = new List<string>();

            // Validate required fields
            if (string.IsNullOrWhiteSpace(ticket.FullName))
                validationErrors.Add("Full Name is required.");

            if (string.IsNullOrWhiteSpace(ticket.MobileNumber))
                validationErrors.Add("Mobile Number is required.");
            else if (!IsValidMobileNumber(ticket.MobileNumber))
                validationErrors.Add("Mobile Number is not valid.");

            if (string.IsNullOrWhiteSpace(ticket.Email))
                validationErrors.Add("Email is required.");
            else if (!IsValidEmail(ticket.Email))
                validationErrors.Add("Email is not valid.");

            if (ticket.IssueTypeID <= 0)
                validationErrors.Add("Please select an Issue Type.");

            if (string.IsNullOrWhiteSpace(ticket.Description))
                validationErrors.Add("Description is required.");
            else if (ticket.Description.Length < 10)
                validationErrors.Add("Description must be at least 10 characters.");

            if (string.IsNullOrWhiteSpace(ticket.Priority))
                validationErrors.Add("Priority is required.");
            else if (!IsValidPriority(ticket.Priority))
                validationErrors.Add("Priority must be Low, Medium, or High.");

            // If validation errors exist, return -1
            if (validationErrors.Count > 0)
                return (-1, validationErrors);

            // Set default status
            ticket.Status = "Open";

            try
            {
                int ticketId = _ticketDAL.InsertTicket(ticket);
                return (ticketId, validationErrors);
            }
            catch (Exception ex)
            {
                validationErrors.Add($"An error occurred while creating the ticket: {ex.Message}");
                return (-1, validationErrors);
            }
        }

        // Update existing ticket
        public (bool Success, List<string> ValidationErrors) UpdateTicket(CustomerTicket ticket)
        {
            var validationErrors = new List<string>();

            // Validate required fields
            if (ticket.TicketID <= 0)
                validationErrors.Add("Ticket ID is required.");

            if (string.IsNullOrWhiteSpace(ticket.FullName))
                validationErrors.Add("Full Name is required.");

            if (string.IsNullOrWhiteSpace(ticket.MobileNumber))
                validationErrors.Add("Mobile Number is required.");
            else if (!IsValidMobileNumber(ticket.MobileNumber))
                validationErrors.Add("Mobile Number is not valid.");

            if (string.IsNullOrWhiteSpace(ticket.Email))
                validationErrors.Add("Email is required.");
            else if (!IsValidEmail(ticket.Email))
                validationErrors.Add("Email is not valid.");

            if (ticket.IssueTypeID <= 0)
                validationErrors.Add("Please select an Issue Type.");

            if (string.IsNullOrWhiteSpace(ticket.Description))
                validationErrors.Add("Description is required.");
            else if (ticket.Description.Length < 10)
                validationErrors.Add("Description must be at least 10 characters.");

            if (string.IsNullOrWhiteSpace(ticket.Priority))
                validationErrors.Add("Priority is required.");
            else if (!IsValidPriority(ticket.Priority))
                validationErrors.Add("Priority must be Low, Medium, or High.");

            if (string.IsNullOrWhiteSpace(ticket.Status))
                validationErrors.Add("Status is required.");

            // If validation errors exist, return false
            if (validationErrors.Count > 0)
                return (false, validationErrors);

            try
            {
                _ticketDAL.UpdateTicket(ticket);
                return (true, validationErrors);
            }
            catch (Exception ex)
            {
                validationErrors.Add($"An error occurred while updating the ticket: {ex.Message}");
                return (false, validationErrors);
            }
        }

        // Get all tickets with optional filters
        public List<CustomerTicket> GetAllTickets(int? issueTypeId = null, string priority = null, string status = null)
        {
            try
            {
                return _ticketDAL.GetAllTickets(issueTypeId, priority, status);
            }
            catch (Exception)
            {
                // Return empty list on error
                return new List<CustomerTicket>();
            }
        }

        // Get single ticket by ID
        public CustomerTicket GetTicketById(int ticketId)
        {
            try
            {
                return _ticketDAL.GetTicketById(ticketId);
            }
            catch (Exception)
            {
                return null;
            }
        }

        // Get all issue types
        public List<IssueType> GetAllIssueTypes()
        {
            try
            {
                return _ticketDAL.GetAllIssueTypes();
            }
            catch (Exception)
            {
                return new List<IssueType>();
            }
        }

        // Get ticket counts by status
        public List<TicketStatusCount> GetTicketCountsByStatus()
        {
            try
            {
                return _ticketDAL.GetTicketCountsByStatus();
            }
            catch (Exception)
            {
                return new List<TicketStatusCount>();
            }
        }

        // Validation helper methods
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private bool IsValidMobileNumber(string mobileNumber)
        {
            // Simple validation - adjust based on requirements
            return Regex.IsMatch(mobileNumber, @"^[0-9+\-\s()]{10,}$");
        }

        private bool IsValidPriority(string priority)
        {
            return priority == "Low" || priority == "Medium" || priority == "High";
        }

        // Get priority options for dropdown
        public List<string> GetPriorityOptions()
        {
            return new List<string> { "Low", "Medium", "High" };
        }

        // Get status options for dropdown
        public List<string> GetStatusOptions()
        {
            return new List<string> { "Open", "In Progress", "Resolved", "Closed" };
        }
    }
}