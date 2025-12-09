using CRM_Travel_Agent.Data;
using CRM_Travel_Agent.Models;

namespace CRM_Travel_Agent.Services
{
    public class DatabaseSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            // Check if already seeded
            if (context.Users.Any())
            {
                return;
            }

            // Create Departments
            var departments = new List<Department>
            {
                new Department
                {
                    Name = "Sales",
                    Description = "Handles sales and booking inquiries",
                    CreatedAt = DateTime.UtcNow
                },
                new Department
                {
                    Name = "Support",
                    Description = "Customer support and assistance",
                    CreatedAt = DateTime.UtcNow
                },
                new Department
                {
                    Name = "Billing",
                    Description = "Payment and billing issues",
                    CreatedAt = DateTime.UtcNow
                },
                new Department
                {
                    Name = "Operations",
                    Description = "Travel operations and logistics",
                    CreatedAt = DateTime.UtcNow
                }
            };

            context.Departments.AddRange(departments);
            await context.SaveChangesAsync();

            // Create Admin User
            var admin = new User
            {
                Name = "System Administrator",
                Email = "admin@travelcrm.com",
                PasswordHash = "Admin123!", // In production, use proper password hashing
                Role = UserRole.Admin,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            context.Users.Add(admin);
            await context.SaveChangesAsync();

            // Create Sub-Admins
            var subAdmins = new List<User>
            {
                new User
                {
                    Name = "Sales Manager",
                    Email = "sales.manager@travelcrm.com",
                    PasswordHash = "Sales123!",
                    Role = UserRole.SubAdmin,
                    DepartmentId = departments[0].Id,
                    CreatedById = admin.Id,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                },
                new User
                {
                    Name = "Support Manager",
                    Email = "support.manager@travelcrm.com",
                    PasswordHash = "Support123!",
                    Role = UserRole.SubAdmin,
                    DepartmentId = departments[1].Id,
                    CreatedById = admin.Id,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                }
            };

            context.Users.AddRange(subAdmins);
            await context.SaveChangesAsync();

            // Create Assignees
            var assignees = new List<User>
            {
                new User
                {
                    Name = "John Smith",
                    Email = "john.smith@travelcrm.com",
                    PasswordHash = "John123!",
                    Role = UserRole.Assignee,
                    DepartmentId = departments[0].Id,
                    CreatedById = subAdmins[0].Id,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                },
                new User
                {
                    Name = "Sarah Johnson",
                    Email = "sarah.johnson@travelcrm.com",
                    PasswordHash = "Sarah123!",
                    Role = UserRole.Assignee,
                    DepartmentId = departments[0].Id,
                    CreatedById = subAdmins[0].Id,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                },
                new User
                {
                    Name = "Mike Wilson",
                    Email = "mike.wilson@travelcrm.com",
                    PasswordHash = "Mike123!",
                    Role = UserRole.Assignee,
                    DepartmentId = departments[1].Id,
                    CreatedById = subAdmins[1].Id,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                },
                new User
                {
                    Name = "Emily Davis",
                    Email = "emily.davis@travelcrm.com",
                    PasswordHash = "Emily123!",
                    Role = UserRole.Assignee,
                    DepartmentId = departments[1].Id,
                    CreatedById = subAdmins[1].Id,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                }
            };

            context.Users.AddRange(assignees);
            await context.SaveChangesAsync();

            // Create Sample Tickets
            var tickets = new List<Ticket>
            {
                new Ticket
                {
                    TicketNumber = "TKT-20251207100000-1001",
                    Subject = "Flight Booking Inquiry",
                    Content = "I would like to book a flight from New York to London for next week.",
                    Status = TicketStatus.Active,
                    Source = MessageSource.Email,
                    SenderEmail = "customer1@example.com",
                    SenderName = "Jane Doe",
                    DepartmentId = departments[0].Id,
                    AssignedToId = assignees[0].Id,
                    Priority = 2,
                    CreatedAt = DateTime.UtcNow.AddDays(-2),
                    AssignedAt = DateTime.UtcNow.AddDays(-2),
                    SlaDeadline = DateTime.UtcNow.AddHours(22)
                },
                new Ticket
                {
                    TicketNumber = "TKT-20251207110000-1002",
                    Subject = "Payment Issue",
                    Content = "My credit card was charged twice for the same booking.",
                    Status = TicketStatus.Pending,
                    Source = MessageSource.WhatsApp,
                    SenderEmail = "customer2@example.com",
                    SenderPhone = "+1234567890",
                    SenderName = "Bob Smith",
                    DepartmentId = departments[2].Id,
                    Priority = 3,
                    CreatedAt = DateTime.UtcNow.AddDays(-1),
                    SlaDeadline = DateTime.UtcNow.AddHours(10)
                },
                new Ticket
                {
                    TicketNumber = "TKT-20251207120000-1003",
                    Subject = "Change Flight Date",
                    Content = "Need to change my flight date from Dec 15 to Dec 20.",
                    Status = TicketStatus.Closed,
                    Source = MessageSource.Email,
                    SenderEmail = "customer3@example.com",
                    SenderName = "Alice Brown",
                    DepartmentId = departments[1].Id,
                    AssignedToId = assignees[2].Id,
                    Priority = 1,
                    CreatedAt = DateTime.UtcNow.AddDays(-5),
                    AssignedAt = DateTime.UtcNow.AddDays(-5),
                    ClosedAt = DateTime.UtcNow.AddDays(-4),
                    ClosedById = assignees[2].Id,
                    SlaDeadline = DateTime.UtcNow.AddDays(-4)
                }
            };

            context.Tickets.AddRange(tickets);
            await context.SaveChangesAsync();

            // Create Sample Knowledge Base
            var knowledgeBase = new List<ChatbotKnowledgeBase>
            {
                new ChatbotKnowledgeBase
                {
                    Question = "How do I change my flight booking?",
                    Answer = "To change your flight booking, please provide your booking reference number and the new preferred dates. Our team will check availability and process the change. Note that change fees may apply.",
                    Category = "Bookings",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new ChatbotKnowledgeBase
                {
                    Question = "What is your refund policy?",
                    Answer = "Refunds depend on the ticket type. Flexible tickets can be refunded with a small fee, while non-refundable tickets may only be eligible for a credit voucher. Please check your booking terms.",
                    Category = "Billing",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new ChatbotKnowledgeBase
                {
                    Question = "How can I check my booking status?",
                    Answer = "You can check your booking status by logging into our portal with your booking reference and email, or reply with your booking number and we'll provide the current status.",
                    Category = "Support",
                    DepartmentId = departments[1].Id,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            };

            context.ChatbotKnowledgeBase.AddRange(knowledgeBase);
            await context.SaveChangesAsync();

            // Create Sample Ticket Notes
            var notes = new List<TicketNote>
            {
                new TicketNote
                {
                    TicketId = tickets[0].Id,
                    CreatedById = assignees[0].Id,
                    Content = "Contacted customer to discuss flight options. Waiting for preferred times.",
                    IsInternal = false,
                    CreatedAt = DateTime.UtcNow.AddDays(-2).AddHours(2)
                },
                new TicketNote
                {
                    TicketId = tickets[2].Id,
                    CreatedById = assignees[2].Id,
                    Content = "Flight date changed successfully. Confirmation email sent.",
                    IsInternal = false,
                    CreatedAt = DateTime.UtcNow.AddDays(-4).AddHours(1)
                }
            };

            context.TicketNotes.AddRange(notes);
            await context.SaveChangesAsync();

            // Create Sample Ticket History
            var history = new List<TicketHistory>
            {
                new TicketHistory
                {
                    TicketId = tickets[0].Id,
                    ChangedById = admin.Id,
                    Action = "Ticket Created",
                    OldValue = null,
                    NewValue = "Active",
                    CreatedAt = DateTime.UtcNow.AddDays(-2)
                },
                new TicketHistory
                {
                    TicketId = tickets[0].Id,
                    ChangedById = subAdmins[0].Id,
                    Action = "Ticket Assigned",
                    OldValue = null,
                    NewValue = assignees[0].Name,
                    CreatedAt = DateTime.UtcNow.AddDays(-2).AddMinutes(5)
                },
                new TicketHistory
                {
                    TicketId = tickets[2].Id,
                    ChangedById = assignees[2].Id,
                    Action = "Status Changed",
                    OldValue = "Active",
                    NewValue = "Closed",
                    CreatedAt = DateTime.UtcNow.AddDays(-4)
                }
            };

            context.TicketHistories.AddRange(history);
            await context.SaveChangesAsync();

            Console.WriteLine("Database seeded successfully!");
        }
    }
}
