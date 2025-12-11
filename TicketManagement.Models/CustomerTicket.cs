using System;

namespace TicketManagement.Models
{
    public class CustomerTicket
    {
        public int TicketID { get; set; }
        public string FullName { get; set; }
        public string MobileNumber { get; set; }
        public string Email { get; set; }
        public int IssueTypeID { get; set; }
        public string IssueTypeName { get; set; }
        public string Description { get; set; }
        public string Priority { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}