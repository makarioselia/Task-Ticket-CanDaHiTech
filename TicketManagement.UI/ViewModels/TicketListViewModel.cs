using System.Collections.Generic;
using TicketManagement.Models;

namespace TicketManagement.UI.ViewModels
{
    public class TicketListViewModel
    {
        public List<CustomerTicket> Tickets { get; set; }
        public List<IssueType> IssueTypes { get; set; }
        public List<string> PriorityOptions { get; set; }
        public List<string> StatusOptions { get; set; }

        // Filters
        public int? SelectedIssueTypeId { get; set; }
        public string SelectedPriority { get; set; }
        public string SelectedStatus { get; set; }
    }
}