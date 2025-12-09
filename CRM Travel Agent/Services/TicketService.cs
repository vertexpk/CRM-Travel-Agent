using CRM_Travel_Agent.Models;
using CRM_Travel_Agent.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;
using CRM_Travel_Agent.Hubs;

namespace CRM_Travel_Agent.Services
{
    public interface ITicketService
    {
        Task<Ticket> CreateTicketAsync(Ticket ticket);
        Task<Ticket?> GetTicketByIdAsync(int id);
        Task<Ticket?> GetTicketByNumberAsync(string ticketNumber);
        Task<Ticket?> GetTicketByEmailMessageIdAsync(string emailMessageId);
        Task<bool> UpdateTicketAsync(Ticket ticket);
        Task<bool> AssignTicketAsync(int ticketId, int assigneeId, int assignedById);
        Task<bool> UpdateTicketStatusAsync(int ticketId, TicketStatus status, int changedById);
        Task<bool> CloseTicketAsync(int ticketId, int closedById);
        Task<List<Ticket>> GetTicketsByStatusAsync(TicketStatus status);
        Task<List<Ticket>> GetTicketsByDepartmentAsync(int departmentId);
        Task<List<Ticket>> GetTicketsByAssigneeAsync(int assigneeId);
        Task<bool> AddTicketNoteAsync(TicketNote note);
        Task<bool> AddTicketHistoryAsync(TicketHistory history);
        Task<List<TicketNote>> GetTicketNotesAsync(int ticketId, bool includeInternal);
        string GenerateTicketNumber();
    }

    public class TicketService : ITicketService
    {
        private readonly ApplicationDbContext _context;
        private readonly INotificationService _notificationService;
        private readonly IHubContext<TicketHub> _hubContext;

        public TicketService(
            ApplicationDbContext context, 
            INotificationService notificationService,
            IHubContext<TicketHub> hubContext)
        {
            _context = context;
            _notificationService = notificationService;
            _hubContext = hubContext;
        }

        public string GenerateTicketNumber()
        {
            var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
            var random = new Random().Next(1000, 9999);
            return $"TKT-{timestamp}-{random}";
        }

        public async Task<Ticket> CreateTicketAsync(Ticket ticket)
        {
            if (string.IsNullOrEmpty(ticket.TicketNumber))
            {
                ticket.TicketNumber = GenerateTicketNumber();
            }

            ticket.CreatedAt = DateTime.UtcNow;
            ticket.Status = TicketStatus.Active;

            // Set SLA deadline (24 hours by default)
            ticket.SlaDeadline = DateTime.UtcNow.AddHours(24);

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            // Add history entry
            await AddHistoryEntryAsync(ticket.Id, 0, "Ticket Created", null, ticket.Status.ToString());

            // Notify relevant users
            await _notificationService.NotifyNewTicketAsync(ticket);

            // Broadcast to dashboard for real-time updates
            await _hubContext.Clients.All.SendAsync("NewTicketCreated", new
            {
                ticketId = ticket.Id,
                ticketNumber = ticket.TicketNumber,
                subject = ticket.Subject,
                status = ticket.Status.ToString(),
                priority = ticket.Priority,
                source = ticket.Source.ToString(),
                departmentId = ticket.DepartmentId,
                createdAt = ticket.CreatedAt
            });

            return ticket;
        }

        public async Task<Ticket?> GetTicketByIdAsync(int id)
        {
            return await _context.Tickets
                .Include(t => t.Department)
                .Include(t => t.AssignedTo)
                .Include(t => t.ClosedBy)
                .Include(t => t.Notes)
                .Include(t => t.History)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<Ticket?> GetTicketByNumberAsync(string ticketNumber)
        {
            return await _context.Tickets
                .Include(t => t.Department)
                .Include(t => t.AssignedTo)
                .FirstOrDefaultAsync(t => t.TicketNumber == ticketNumber);
        }

        public async Task<Ticket?> GetTicketByEmailMessageIdAsync(string emailMessageId)
        {
            if (string.IsNullOrWhiteSpace(emailMessageId))
                return null;

            return await _context.Tickets
                .FirstOrDefaultAsync(t => t.EmailMessageId == emailMessageId);
        }

        public async Task<bool> AssignTicketAsync(int ticketId, int assigneeId, int assignedById)
        {
            var ticket = await GetTicketByIdAsync(ticketId);
            if (ticket == null) return false;

            var assignee = await _context.Users.FindAsync(assigneeId);
            if (assignee == null || assignee.Role != UserRole.Assignee) return false;

            var assignedBy = await _context.Users.FindAsync(assignedById);
            if (assignedBy == null) return false;

            // Only Admin and SubAdmin can assign
            if (assignedBy.Role != UserRole.Admin && assignedBy.Role != UserRole.SubAdmin)
            {
                return false;
            }

            var oldAssignee = ticket.AssignedTo?.Name;
            ticket.AssignedToId = assigneeId;
            ticket.AssignedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            await AddHistoryEntryAsync(ticketId, assignedById, "Ticket Assigned", 
                oldAssignee, assignee.Name);

            // Notify assignee
            await _notificationService.NotifyTicketAssignedAsync(ticket, assigneeId);

            // Broadcast real-time update
            await _hubContext.Clients.Group($"ticket_{ticketId}").SendAsync("TicketAssigned", new
            {
                ticketId,
                assigneeId,
                assigneeName = assignee.Name,
                assignedAt = ticket.AssignedAt
            });

            return true;
        }

        public async Task<bool> UpdateTicketStatusAsync(int ticketId, TicketStatus status, int changedById)
        {
            var ticket = await GetTicketByIdAsync(ticketId);
            if (ticket == null) return false;

            var oldStatus = ticket.Status;
            ticket.Status = status;

            if (status == TicketStatus.Closed)
            {
                ticket.ClosedAt = DateTime.UtcNow;
                ticket.ClosedById = changedById;
            }

            await _context.SaveChangesAsync();

            await AddHistoryEntryAsync(ticketId, changedById, "Status Changed", 
                oldStatus.ToString(), status.ToString());

            await _notificationService.NotifyTicketStatusChangedAsync(ticket, oldStatus);

            // Broadcast real-time update to ticket page
            await _hubContext.Clients.Group($"ticket_{ticketId}").SendAsync("TicketStatusChanged", new
            {
                ticketId,
                status = status.ToString(),
                closedAt = ticket.ClosedAt
            });

            // Broadcast to dashboard for metrics update
            await _hubContext.Clients.All.SendAsync("TicketStatusUpdated", new
            {
                ticketId,
                oldStatus = oldStatus.ToString(),
                newStatus = status.ToString(),
                closedAt = ticket.ClosedAt
            });

            return true;
        }

        public async Task<bool> CloseTicketAsync(int ticketId, int closedById)
        {
            return await UpdateTicketStatusAsync(ticketId, TicketStatus.Closed, closedById);
        }

        public async Task<List<Ticket>> GetTicketsByStatusAsync(TicketStatus status)
        {
            return await _context.Tickets
                .Include(t => t.Department)
                .Include(t => t.AssignedTo)
                .Where(t => t.Status == status)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Ticket>> GetTicketsByDepartmentAsync(int departmentId)
        {
            return await _context.Tickets
                .Include(t => t.AssignedTo)
                .Where(t => t.DepartmentId == departmentId)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Ticket>> GetTicketsByAssigneeAsync(int assigneeId)
        {
            return await _context.Tickets
                .Include(t => t.Department)
                .Where(t => t.AssignedToId == assigneeId)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> AddTicketNoteAsync(TicketNote note)
        {
            note.CreatedAt = DateTime.UtcNow;
            _context.TicketNotes.Add(note);
            var result = await _context.SaveChangesAsync() > 0;

            if (result)
            {
                await AddHistoryEntryAsync(note.TicketId, note.CreatedById, 
                    note.IsInternal ? "Internal Note Added" : "Note Added", null, null);

                // Broadcast real-time update
                var noteWithUser = await _context.TicketNotes
                    .Include(n => n.CreatedBy)
                    .FirstOrDefaultAsync(n => n.Id == note.Id);

                await _hubContext.Clients.Group($"ticket_{note.TicketId}").SendAsync("NoteAdded", new
                {
                    noteId = note.Id,
                    ticketId = note.TicketId,
                    content = note.Content,
                    createdBy = noteWithUser?.CreatedBy?.Name ?? "Unknown",
                    createdAt = note.CreatedAt,
                    isInternal = note.IsInternal
                });
            }

            return result;
        }

        public async Task<List<TicketNote>> GetTicketNotesAsync(int ticketId, bool includeInternal)
        {
            var query = _context.TicketNotes
                .Include(n => n.CreatedBy)
                .Where(n => n.TicketId == ticketId);

            if (!includeInternal)
            {
                query = query.Where(n => !n.IsInternal);
            }

            return await query.OrderBy(n => n.CreatedAt).ToListAsync();
        }

        public async Task<bool> UpdateTicketAsync(Ticket ticket)
        {
            _context.Tickets.Update(ticket);
            var result = await _context.SaveChangesAsync() > 0;

            if (result)
            {
                // Broadcast real-time update for department/priority changes
                await _hubContext.Clients.Group($"ticket_{ticket.Id}").SendAsync("TicketUpdated", new
                {
                    ticketId = ticket.Id,
                    departmentId = ticket.DepartmentId,
                    priority = ticket.Priority,
                    assignedToId = ticket.AssignedToId
                });
            }

            return result;
        }

        public async Task<bool> AddTicketHistoryAsync(TicketHistory history)
        {
            _context.TicketHistories.Add(history);
            return await _context.SaveChangesAsync() > 0;
        }

        private async Task AddHistoryEntryAsync(int ticketId, int changedById, string action, 
            string? oldValue, string? newValue)
        {
            var history = new TicketHistory
            {
                TicketId = ticketId,
                ChangedById = changedById > 0 ? changedById : 1, // System user if 0
                Action = action,
                OldValue = oldValue,
                NewValue = newValue,
                CreatedAt = DateTime.UtcNow
            };

            _context.TicketHistories.Add(history);
            await _context.SaveChangesAsync();
        }
    }
}
