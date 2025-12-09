using Microsoft.AspNetCore.SignalR;

namespace CRM_Travel_Agent.Hubs
{
    public class TicketHub : Hub
    {
        public async Task JoinTicketGroup(int ticketId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"ticket_{ticketId}");
        }

        public async Task LeaveTicketGroup(int ticketId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"ticket_{ticketId}");
        }
    }
}
