using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TicketManagement.Models;

namespace TicketManagement.UI.ViewModels
{
    public class TicketViewModel
    {
        public int TicketID { get; set; }

        [Required(ErrorMessage = "Full Name is required")]
        [Display(Name = "Full Name")]
        [StringLength(100, ErrorMessage = "Full Name cannot exceed 100 characters")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Mobile Number is required")]
        [Display(Name = "Mobile Number")]
        [RegularExpression(@"^[0-9+\-\s()]{10,}$", ErrorMessage = "Please enter a valid mobile number")]
        public string MobileNumber { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Please select an issue type")]
        [Display(Name = "Issue Type")]
        public int IssueTypeID { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(5000, ErrorMessage = "Description cannot exceed 5000 characters")]
        [MinLength(10, ErrorMessage = "Description must be at least 10 characters")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Please select priority")]
        public string Priority { get; set; }

        [Display(Name = "Status")]
        public string Status { get; set; }

        [Display(Name = "Created Date")]
        public string CreatedDate { get; set; }

        // For dropdowns
        public List<IssueType> IssueTypes { get; set; }
        public List<string> PriorityOptions { get; set; }
        public List<string> StatusOptions { get; set; }
    }
}