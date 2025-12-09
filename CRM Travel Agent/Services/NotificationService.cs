using CRM_Travel_Agent.Models;
using CRM_Travel_Agent.Data;
using Microsoft.EntityFrameworkCore;

namespace CRM_Travel_Agent.Services
{
    public interface INotificationService
    {
        Task NotifyNewTicketAsync(Ticket ticket);
        Task NotifyTicketAssignedAsync(Ticket ticket, int assigneeId);
        Task NotifyTicketStatusChangedAsync(Ticket ticket, TicketStatus oldStatus);
        Task NotifyTicketClosedAsync(Ticket ticket);
        Task NotifySlaWarningAsync(Ticket ticket);
        Task<List<Notification>> GetUserNotificationsAsync(int userId, bool unreadOnly = false);
        Task<bool> MarkAsReadAsync(int notificationId);
    }

    public class NotificationService : INotificationService
    {
        private readonly ApplicationDbContext _context;

        public NotificationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task NotifyNewTicketAsync(Ticket ticket)
        {
            var usersToNotify = await GetUsersToNotifyForDepartment(ticket.DepartmentId);
            
            foreach (var user in usersToNotify)
            {
                await CreateNotificationAsync(user.Id, NotificationType.NewTicket, 
                    $"New ticket #{ticket.TicketNumber} created", ticket.Id);
            }
        }

        public async Task NotifyTicketAssignedAsync(Ticket ticket, int assigneeId)
        {
            await CreateNotificationAsync(assigneeId, NotificationType.TicketAssigned,
                $"Ticket #{ticket.TicketNumber} has been assigned to you", ticket.Id);
        }

        public async Task NotifyTicketStatusChangedAsync(Ticket ticket, TicketStatus oldStatus)
        {
            if (ticket.AssignedToId.HasValue)
            {
                await CreateNotificationAsync(ticket.AssignedToId.Value, 
                    NotificationType.TicketStatusChanged,
                    $"Ticket #{ticket.TicketNumber} status changed from {oldStatus} to {ticket.Status}", 
                    ticket.Id);
            }
        }

        public async Task NotifyTicketClosedAsync(Ticket ticket)
        {
            var usersToNotify = await GetUsersToNotifyForDepartment(ticket.DepartmentId);
            
            foreach (var user in usersToNotify)
            {
                await CreateNotificationAsync(user.Id, NotificationType.TicketClosed,
                    $"Ticket #{ticket.TicketNumber} has been closed", ticket.Id);
            }
        }

        public async Task NotifySlaWarningAsync(Ticket ticket)
        {
            if (ticket.AssignedToId.HasValue)
            {
                await CreateNotificationAsync(ticket.AssignedToId.Value, 
                    NotificationType.SlaWarning,
                    $"SLA Warning: Ticket #{ticket.TicketNumber} is approaching deadline", 
                    ticket.Id);
            }
        }

        public async Task<List<Notification>> GetUserNotificationsAsync(int userId, bool unreadOnly = false)
        {
            var query = _context.Notifications
                .Include(n => n.Ticket)
                .Where(n => n.UserId == userId);

            if (unreadOnly)
            {
                query = query.Where(n => !n.IsRead);
            }

            return await query
                .OrderByDescending(n => n.CreatedAt)
                .Take(50)
                .ToListAsync();
        }

        public async Task<bool> MarkAsReadAsync(int notificationId)
        {
            var notification = await _context.Notifications.FindAsync(notificationId);
            if (notification == null) return false;

            notification.IsRead = true;
            notification.ReadAt = DateTime.UtcNow;
            
            return await _context.SaveChangesAsync() > 0;
        }

        private async Task CreateNotificationAsync(int userId, NotificationType type, 
            string message, int? ticketId)
        {
            var notification = new Notification
            {
                UserId = userId,
                Type = type,
                Message = message,
                TicketId = ticketId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
        }

        private async Task<List<User>> GetUsersToNotifyForDepartment(int? departmentId)
        {
            var query = _context.Users.Where(u => u.IsActive);

            if (departmentId.HasValue)
            {
                query = query.Where(u => u.DepartmentId == departmentId && 
                    (u.Role == UserRole.Admin || u.Role == UserRole.SubAdmin));
            }
            else
            {
                query = query.Where(u => u.Role == UserRole.Admin);
            }

            return await query.ToListAsync();
        }
    }
}
