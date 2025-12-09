using Microsoft.AspNetCore.Mvc;
using CRM_Travel_Agent.Services;
using CRM_Travel_Agent.Models;
using CRM_Travel_Agent.Models.ViewModels;
using CRM_Travel_Agent.Filters;

namespace CRM_Travel_Agent.Controllers
{
    [SessionAuth]
    public class TicketsController : Controller
    {
        private readonly ITicketService _ticketService;
        private readonly IUserService _userService;
        private readonly IDepartmentService _departmentService;
        private readonly IChatbotService _chatbotService;

        public TicketsController(
            ITicketService ticketService,
            IUserService userService,
            IDepartmentService departmentService,
            IChatbotService chatbotService)
        {
            _ticketService = ticketService;
            _userService = userService;
            _departmentService = departmentService;
            _chatbotService = chatbotService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            TicketStatus? status = null, 
            int? departmentId = null, 
            int? assigneeId = null)
        {
            List<Ticket> tickets;

            if (status.HasValue)
            {
                tickets = await _ticketService.GetTicketsByStatusAsync(status.Value);
            }
            else if (departmentId.HasValue)
            {
                tickets = await _ticketService.GetTicketsByDepartmentAsync(departmentId.Value);
            }
            else if (assigneeId.HasValue)
            {
                tickets = await _ticketService.GetTicketsByAssigneeAsync(assigneeId.Value);
            }
            else
            {
                // Get all active tickets by default
                tickets = await _ticketService.GetTicketsByStatusAsync(TicketStatus.Active);
            }

            var departments = await _departmentService.GetAllDepartmentsAsync();
            var users = await _userService.GetAllUsersAsync();

            var viewModel = new TicketListViewModel
            {
                Tickets = tickets,
                FilterStatus = status,
                FilterDepartment = departmentId,
                FilterAssignee = assigneeId,
                TotalCount = tickets.Count,
                Departments = departments,
                Users = users.Where(u => u.Role == UserRole.Assignee || u.Role == UserRole.SubAdmin).ToList()
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var ticket = await _ticketService.GetTicketByIdAsync(id);
            if (ticket == null)
            {
                return NotFound();
            }

            // TODO: Get current user from session
            var currentUserId = 1;
            var currentUser = await _userService.GetUserByIdAsync(currentUserId);

            var notes = await _ticketService.GetTicketNotesAsync(id, 
                currentUser?.Role == UserRole.Admin || currentUser?.Role == UserRole.SubAdmin);

            // Get assignees - if ticket has no department, get all assignees
            var assignees = ticket.DepartmentId.HasValue
                ? await _userService.GetAssigneesByDepartmentAsync(ticket.DepartmentId.Value)
                : await _userService.GetAllUsersAsync().ContinueWith(t => 
                    t.Result.Where(u => u.Role == UserRole.Assignee || u.Role == UserRole.SubAdmin).ToList());

            var departments = await _departmentService.GetAllDepartmentsAsync();

            var viewModel = new TicketDetailViewModel
            {
                Ticket = ticket,
                Notes = notes,
                History = ticket.History.OrderByDescending(h => h.CreatedAt).ToList(),
                AvailableAssignees = assignees,
                AvailableDepartments = departments,
                CanEdit = currentUser?.Role != UserRole.Assignee,
                CanAssign = currentUser?.Role == UserRole.Admin || currentUser?.Role == UserRole.SubAdmin,
                CanClose = true
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var departments = await _departmentService.GetAllDepartmentsAsync();
            
            var viewModel = new CreateTicketViewModel
            {
                Departments = departments
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTicketViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Departments = await _departmentService.GetAllDepartmentsAsync();
                return View(model);
            }

            var ticket = new Ticket
            {
                Subject = model.Subject,
                Content = model.Content,
                SenderEmail = model.SenderEmail,
                SenderPhone = model.SenderPhone,
                SenderName = model.SenderName,
                DepartmentId = model.DepartmentId,
                Priority = model.Priority,
                Source = MessageSource.Manual
            };

            ticket = await _ticketService.CreateTicketAsync(ticket);

            TempData["Success"] = $"Ticket {ticket.TicketNumber} created successfully";
            return RedirectToAction(nameof(Details), new { id = ticket.Id });
        }

        [HttpPost]
        public async Task<IActionResult> Assign(int ticketId, int assigneeId)
        {
            // TODO: Get current user from session
            var currentUserId = 1;

            var result = await _ticketService.AssignTicketAsync(ticketId, assigneeId, currentUserId);

            if (result)
            {
                TempData["Success"] = "Ticket assigned successfully";
            }
            else
            {
                TempData["Error"] = "Failed to assign ticket";
            }

            return RedirectToAction(nameof(Details), new { id = ticketId });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateDepartment(int ticketId, int? departmentId)
        {
            // TODO: Get current user from session
            var currentUserId = 1;

            var ticket = await _ticketService.GetTicketByIdAsync(ticketId);
            if (ticket == null)
            {
                TempData["Error"] = "Ticket not found";
                return RedirectToAction(nameof(Index));
            }

            ticket.DepartmentId = departmentId;
            
            // Clear assignment if department changed
            if (ticket.AssignedToId.HasValue)
            {
                var assignedUser = await _userService.GetUserByIdAsync(ticket.AssignedToId.Value);
                if (assignedUser != null && assignedUser.DepartmentId != departmentId)
                {
                    ticket.AssignedToId = null;
                    ticket.AssignedAt = null;
                }
            }

            var result = await _ticketService.UpdateTicketAsync(ticket);

            if (result)
            {
                // Add history entry
                var history = new TicketHistory
                {
                    TicketId = ticketId,
                    ChangedById = currentUserId,
                    Action = "Department Updated",
                    OldValue = ticket.Department?.Name,
                    NewValue = departmentId.HasValue ? (await _departmentService.GetDepartmentByIdAsync(departmentId.Value))?.Name : "None",
                    CreatedAt = DateTime.UtcNow
                };
                await _ticketService.AddTicketHistoryAsync(history);

                TempData["Success"] = "Department updated successfully";
            }
            else
            {
                TempData["Error"] = "Failed to update department";
            }

            return RedirectToAction(nameof(Details), new { id = ticketId });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int ticketId, TicketStatus status)
        {
            // TODO: Get current user from session
            var currentUserId = 1;

            var result = await _ticketService.UpdateTicketStatusAsync(ticketId, status, currentUserId);

            if (result)
            {
                TempData["Success"] = "Ticket status updated successfully";
            }
            else
            {
                TempData["Error"] = "Failed to update ticket status";
            }

            return RedirectToAction(nameof(Details), new { id = ticketId });
        }

        [HttpPost]
        public async Task<IActionResult> AddNote(int ticketId, string content, bool isInternal = false)
        {
            // TODO: Get current user from session
            var currentUserId = 1;

            var note = new TicketNote
            {
                TicketId = ticketId,
                CreatedById = currentUserId,
                Content = content,
                IsInternal = isInternal
            };

            var result = await _ticketService.AddTicketNoteAsync(note);

            if (result)
            {
                TempData["Success"] = "Note added successfully";
            }
            else
            {
                TempData["Error"] = "Failed to add note";
            }

            return RedirectToAction(nameof(Details), new { id = ticketId });
        }

        [HttpPost]
        public async Task<IActionResult> GetSuggestedResponse(string query, int? departmentId = null)
        {
            var response = await _chatbotService.GetSuggestedResponseAsync(query, departmentId);
            return Json(new { response });
        }
    }
}
