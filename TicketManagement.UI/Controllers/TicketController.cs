using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using TicketManagement.BLL;
using TicketManagement.Models;
using TicketManagement.UI.ViewModels;

namespace TicketManagement.UI.Controllers
{
    public class TicketController : Controller
    {
        private readonly TicketBLL _ticketBLL;
        private readonly ILogger<TicketController> _logger;

        public TicketController(TicketBLL ticketBLL, ILogger<TicketController> logger)
        {
            _ticketBLL = ticketBLL;
            _logger = logger;
        }

        // GET: Ticket/Home (Dashboard)
        public IActionResult Home()
        {
            try
            {
                var statusCounts = _ticketBLL.GetTicketCountsByStatus();
                var recentTickets = _ticketBLL.GetAllTickets(null, null, null);

                ViewBag.TotalTickets = recentTickets.Count;
                ViewBag.StatusCounts = statusCounts;
                ViewBag.RecentTickets = recentTickets.Take(10).ToList();

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading dashboard");
                TempData["ErrorMessage"] = $"Error loading dashboard: {ex.Message}";
                return RedirectToAction("Error");
            }
        }

        // GET: Ticket/Index (List tickets with filters)
        public IActionResult Index(int? issueTypeId, string priority, string status)
        {
            try
            {
                var viewModel = new TicketListViewModel
                {
                    Tickets = _ticketBLL.GetAllTickets(issueTypeId, priority, status),
                    IssueTypes = _ticketBLL.GetAllIssueTypes(),
                    PriorityOptions = _ticketBLL.GetPriorityOptions(),
                    StatusOptions = _ticketBLL.GetStatusOptions(),
                    SelectedIssueTypeId = issueTypeId,
                    SelectedPriority = priority,
                    SelectedStatus = status
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading tickets");
                TempData["ErrorMessage"] = $"Error loading tickets: {ex.Message}";
                return RedirectToAction("Error");
            }
        }

        // GET: Ticket/Create
        [HttpGet]
        public IActionResult Create()
        {
            try
            {
                var viewModel = new TicketViewModel
                {
                    IssueTypes = _ticketBLL.GetAllIssueTypes(),
                    PriorityOptions = _ticketBLL.GetPriorityOptions(),
                    Status = "Open" // Default status
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading create form");
                TempData["ErrorMessage"] = $"Error loading create form: {ex.Message}";
                return RedirectToAction("Error");
            }
        }

        // POST: Ticket/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(TicketViewModel viewModel)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // Convert ViewModel to Model
                    var ticket = new CustomerTicket
                    {
                        FullName = viewModel.FullName,
                        MobileNumber = viewModel.MobileNumber,
                        Email = viewModel.Email,
                        IssueTypeID = viewModel.IssueTypeID,
                        Description = viewModel.Description,
                        Priority = viewModel.Priority
                    };

                    // Call BLL to create ticket
                    var (ticketId, validationErrors) = _ticketBLL.CreateTicket(ticket);

                    if (ticketId > 0)
                    {
                        TempData["SuccessMessage"] = $"Ticket #{ticketId} created successfully!";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        // Add validation errors to ModelState
                        foreach (var error in validationErrors)
                        {
                            ModelState.AddModelError("", error);
                        }
                    }
                }

                // If we got this far, something failed; redisplay form
                viewModel.IssueTypes = _ticketBLL.GetAllIssueTypes();
                viewModel.PriorityOptions = _ticketBLL.GetPriorityOptions();
                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating ticket");
                TempData["ErrorMessage"] = $"Error creating ticket: {ex.Message}";
                return RedirectToAction("Error");
            }
        }

        // GET: Ticket/Details/5
        public IActionResult Details(int id)
        {
            try
            {
                var ticket = _ticketBLL.GetTicketById(id);

                if (ticket == null)
                {
                    return NotFound();
                }

                var viewModel = new TicketViewModel
                {
                    TicketID = ticket.TicketID,
                    FullName = ticket.FullName,
                    MobileNumber = ticket.MobileNumber,
                    Email = ticket.Email,
                    IssueTypeID = ticket.IssueTypeID,
                    Description = ticket.Description,
                    Priority = ticket.Priority,
                    Status = ticket.Status,
                    CreatedDate = ticket.CreatedDate.ToString("dd/MM/yyyy HH:mm:ss"),
                    IssueTypes = _ticketBLL.GetAllIssueTypes()
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading ticket details");
                TempData["ErrorMessage"] = $"Error loading ticket details: {ex.Message}";
                return RedirectToAction("Error");
            }
        }

        // GET: Ticket/Edit/5
        [HttpGet]
        public IActionResult Edit(int id)
        {
            try
            {
                var ticket = _ticketBLL.GetTicketById(id);

                if (ticket == null)
                {
                    return NotFound();
                }

                var viewModel = new TicketViewModel
                {
                    TicketID = ticket.TicketID,
                    FullName = ticket.FullName,
                    MobileNumber = ticket.MobileNumber,
                    Email = ticket.Email,
                    IssueTypeID = ticket.IssueTypeID,
                    Description = ticket.Description,
                    Priority = ticket.Priority,
                    Status = ticket.Status,
                    CreatedDate = ticket.CreatedDate.ToString("dd/MM/yyyy HH:mm:ss"),
                    IssueTypes = _ticketBLL.GetAllIssueTypes(),
                    PriorityOptions = _ticketBLL.GetPriorityOptions(),
                    StatusOptions = _ticketBLL.GetStatusOptions()
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading edit form");
                TempData["ErrorMessage"] = $"Error loading edit form: {ex.Message}";
                return RedirectToAction("Error");
            }
        }

        // POST: Ticket/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(TicketViewModel viewModel)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // Convert ViewModel to Model
                    var ticket = new TicketManagement.Models.CustomerTicket
                    {
                        TicketID = viewModel.TicketID,
                        FullName = viewModel.FullName,
                        MobileNumber = viewModel.MobileNumber,
                        Email = viewModel.Email,
                        IssueTypeID = viewModel.IssueTypeID,
                        Description = viewModel.Description,
                        Priority = viewModel.Priority,
                        Status = viewModel.Status
                    };

                    // Call BLL to update ticket
                    var (success, validationErrors) = _ticketBLL.UpdateTicket(ticket);

                    if (success)
                    {
                        TempData["SuccessMessage"] = $"Ticket #{ticket.TicketID} updated successfully!";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        // Add validation errors to ModelState
                        foreach (var error in validationErrors)
                        {
                            ModelState.AddModelError("", error);
                        }
                    }
                }

                // If we got this far, something failed; redisplay form
                viewModel.IssueTypes = _ticketBLL.GetAllIssueTypes();
                viewModel.PriorityOptions = _ticketBLL.GetPriorityOptions();
                viewModel.StatusOptions = _ticketBLL.GetStatusOptions();
                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating ticket");
                TempData["ErrorMessage"] = $"Error updating ticket: {ex.Message}";
                return RedirectToAction("Error");
            }
        }

        // Error page
        public IActionResult Error()
        {
            return View();
        }
    }
}