using Microsoft.AspNetCore.SignalR;
using System.Text.Json;

namespace GFY_GymForYou.UtilityTools
{
    public class ChatHub : Hub
    {
        public async Task JoinGroup(string groupName)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        }

        public async Task LeaveGroup(string groupName)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
        }

        public Task Ping() => Task.CompletedTask;
    }
}
