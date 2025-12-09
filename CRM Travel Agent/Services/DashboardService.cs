using CRM_Travel_Agent.Models;
using CRM_Travel_Agent.Data;
using Microsoft.EntityFrameworkCore;

namespace CRM_Travel_Agent.Services
{
    public class DashboardMetrics
    {
        public int TotalTickets { get; set; }
        public int ActiveTickets { get; set; }
        public int PendingTickets { get; set; }
        public int ClosedTickets { get; set; }
        public double AverageResolutionTimeHours { get; set; }
        public int TicketsDueToday { get; set; }
        public int OverdueTickets { get; set; }
        public List<AssigneePerformance> TopPerformers { get; set; } = new();
        public List<DepartmentStats> DepartmentStatistics { get; set; } = new();
        public List<TicketTrend> TicketTrends { get; set; } = new();
    }

    public class AssigneePerformance
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Department { get; set; }
        public int TicketsClosed { get; set; }
        public int TicketsActive { get; set; }
        public double AverageResolutionTimeHours { get; set; }
        public double EfficiencyScore { get; set; } // Based on time and volume
    }

    public class DepartmentStats
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int TotalTickets { get; set; }
        public int ActiveTickets { get; set; }
        public int PendingTickets { get; set; }
        public int ClosedTickets { get; set; }
        public int AssigneeCount { get; set; }
        public double AverageResolutionTimeHours { get; set; }
    }

    public class TicketTrend
    {
        public DateTime Date { get; set; }
        public int Created { get; set; }
        public int Closed { get; set; }
        public int Pending { get; set; }
    }

    public interface IDashboardService
    {
        Task<DashboardMetrics> GetDashboardMetricsAsync(int? departmentId = null, DateTime? startDate = null, DateTime? endDate = null);
        Task<List<AssigneePerformance>> GetTopPerformersAsync(int? departmentId = null, int count = 10);
        Task<List<DepartmentStats>> GetDepartmentStatisticsAsync();
        Task<List<Ticket>> GetOverdueTicketsAsync();
    }

    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _context;

        public DashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardMetrics> GetDashboardMetricsAsync(
            int? departmentId = null, 
            DateTime? startDate = null, 
            DateTime? endDate = null)
        {
            startDate ??= DateTime.UtcNow.AddDays(-30);
            endDate ??= DateTime.UtcNow;

            var ticketsQuery = _context.Tickets.AsQueryable();

            if (departmentId.HasValue)
            {
                ticketsQuery = ticketsQuery.Where(t => t.DepartmentId == departmentId);
            }

            ticketsQuery = ticketsQuery.Where(t => t.CreatedAt >= startDate && t.CreatedAt <= endDate);

            var tickets = await ticketsQuery.ToListAsync();

            var closedTickets = tickets.Where(t => t.Status == TicketStatus.Closed && t.ClosedAt.HasValue).ToList();
            
            var avgResolutionTime = closedTickets.Any()
                ? closedTickets.Average(t => (t.ClosedAt!.Value - t.CreatedAt).TotalHours)
                : 0;

            var metrics = new DashboardMetrics
            {
                TotalTickets = tickets.Count,
                ActiveTickets = tickets.Count(t => t.Status == TicketStatus.Active),
                PendingTickets = tickets.Count(t => t.Status == TicketStatus.Pending),
                ClosedTickets = tickets.Count(t => t.Status == TicketStatus.Closed),
                AverageResolutionTimeHours = Math.Round(avgResolutionTime, 2),
                TicketsDueToday = await GetTicketsDueTodayCountAsync(departmentId),
                OverdueTickets = await GetOverdueTicketsCountAsync(departmentId),
                TopPerformers = await GetTopPerformersAsync(departmentId, 10),
                DepartmentStatistics = await GetDepartmentStatisticsAsync(),
                TicketTrends = await GetTicketTrendsAsync(departmentId, startDate.Value, endDate.Value)
            };

            return metrics;
        }

        public async Task<List<AssigneePerformance>> GetTopPerformersAsync(int? departmentId = null, int count = 10)
        {
            var assigneesQuery = _context.Users
                .Where(u => u.Role == UserRole.Assignee && u.IsActive);

            if (departmentId.HasValue)
            {
                assigneesQuery = assigneesQuery.Where(u => u.DepartmentId == departmentId);
            }

            var assignees = await assigneesQuery
                .Include(u => u.Department)
                .Include(u => u.AssignedTickets)
                .ToListAsync();

            var performances = assignees.Select(assignee =>
            {
                var closedTickets = assignee.AssignedTickets
                    .Where(t => t.Status == TicketStatus.Closed && t.ClosedAt.HasValue)
                    .ToList();

                var avgResolutionTime = closedTickets.Any()
                    ? closedTickets.Average(t => (t.ClosedAt!.Value - t.CreatedAt).TotalHours)
                    : 0;

                var activeTickets = assignee.AssignedTickets.Count(t => t.Status == TicketStatus.Active);

                return new AssigneePerformance
                {
                    UserId = assignee.Id,
                    UserName = assignee.Name,
                    Department = assignee.Department?.Name ?? "N/A",
                    TicketsClosed = closedTickets.Count,
                    TicketsActive = activeTickets,
                    AverageResolutionTimeHours = Math.Round(avgResolutionTime, 2),
                    EfficiencyScore = 0 // Will be set after ranking
                };
            })
            .OrderByDescending(p => p.TicketsClosed) // Sort by tickets closed
            .ThenBy(p => p.AverageResolutionTimeHours) // Then by faster resolution time
            .Take(count)
            .ToList();

            // Assign ranks 1-5 (or up to count)
            for (int i = 0; i < performances.Count; i++)
            {
                performances[i].EfficiencyScore = i + 1; // Rank: 1, 2, 3, 4, 5...
            }

            return performances;
        }

        public async Task<List<DepartmentStats>> GetDepartmentStatisticsAsync()
        {
            var departments = await _context.Departments
                .Where(d => d.IsActive)
                .Include(d => d.Tickets)
                .Include(d => d.Users)
                .ToListAsync();

            var stats = departments.Select(dept =>
            {
                var closedTickets = dept.Tickets
                    .Where(t => t.Status == TicketStatus.Closed && t.ClosedAt.HasValue)
                    .ToList();

                var avgResolutionTime = closedTickets.Any()
                    ? closedTickets.Average(t => (t.ClosedAt!.Value - t.CreatedAt).TotalHours)
                    : 0;

                return new DepartmentStats
                {
                    DepartmentId = dept.Id,
                    DepartmentName = dept.Name,
                    TotalTickets = dept.Tickets.Count,
                    ActiveTickets = dept.Tickets.Count(t => t.Status == TicketStatus.Active),
                    PendingTickets = dept.Tickets.Count(t => t.Status == TicketStatus.Pending),
                    ClosedTickets = closedTickets.Count,
                    AssigneeCount = dept.Users.Count(u => u.Role == UserRole.Assignee && u.IsActive),
                    AverageResolutionTimeHours = Math.Round(avgResolutionTime, 2)
                };
            })
            .OrderByDescending(s => s.TotalTickets)
            .ToList();

            return stats;
        }

        public async Task<List<Ticket>> GetOverdueTicketsAsync()
        {
            var now = DateTime.UtcNow;
            return await _context.Tickets
                .Include(t => t.AssignedTo)
                .Include(t => t.Department)
                .Where(t => t.Status != TicketStatus.Closed && 
                           t.SlaDeadline.HasValue && 
                           t.SlaDeadline < now)
                .OrderBy(t => t.SlaDeadline)
                .ToListAsync();
        }

        private async Task<int> GetTicketsDueTodayCountAsync(int? departmentId)
        {
            var today = DateTime.UtcNow.Date;
            var tomorrow = today.AddDays(1);

            var query = _context.Tickets
                .Where(t => t.Status != TicketStatus.Closed &&
                           t.SlaDeadline.HasValue &&
                           t.SlaDeadline >= today &&
                           t.SlaDeadline < tomorrow);

            if (departmentId.HasValue)
            {
                query = query.Where(t => t.DepartmentId == departmentId);
            }

            return await query.CountAsync();
        }

        private async Task<int> GetOverdueTicketsCountAsync(int? departmentId)
        {
            var now = DateTime.UtcNow;
            var query = _context.Tickets
                .Where(t => t.Status != TicketStatus.Closed &&
                           t.SlaDeadline.HasValue &&
                           t.SlaDeadline < now);

            if (departmentId.HasValue)
            {
                query = query.Where(t => t.DepartmentId == departmentId);
            }

            return await query.CountAsync();
        }

        private async Task<List<TicketTrend>> GetTicketTrendsAsync(
            int? departmentId, 
            DateTime startDate, 
            DateTime endDate)
        {
            var query = _context.Tickets.AsQueryable();

            if (departmentId.HasValue)
            {
                query = query.Where(t => t.DepartmentId == departmentId);
            }

            var tickets = await query
                .Where(t => t.CreatedAt >= startDate && t.CreatedAt <= endDate)
                .ToListAsync();

            var trends = new List<TicketTrend>();
            var currentDate = startDate.Date;

            while (currentDate <= endDate.Date)
            {
                var nextDate = currentDate.AddDays(1);
                
                trends.Add(new TicketTrend
                {
                    Date = currentDate,
                    Created = tickets.Count(t => t.CreatedAt >= currentDate && t.CreatedAt < nextDate),
                    Closed = tickets.Count(t => t.ClosedAt.HasValue && 
                                                t.ClosedAt >= currentDate && 
                                                t.ClosedAt < nextDate),
                    Pending = tickets.Count(t => t.Status == TicketStatus.Pending && 
                                                t.CreatedAt < nextDate)
                });

                currentDate = nextDate;
            }

            return trends;
        }
    }
}
