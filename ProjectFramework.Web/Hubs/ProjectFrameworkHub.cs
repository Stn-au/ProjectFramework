using Microsoft.AspNetCore.SignalR;
using ProjectFramework.DS.Lib;
using System;
using System.Threading.Tasks;

namespace ProjectFramework.Web.Hubs
{
    public class ProjectFrameworkHub : Hub
    {
        public async Task JoinGroup(string groupName)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
            await Clients.Group(groupName).SendAsync("UserJoined", Context.ConnectionId, DateTime.Now);
        }

        public async Task LeaveGroup(string groupName)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
            await Clients.Group(groupName).SendAsync("UserLeft", Context.ConnectionId, DateTime.Now);
        }

        public async Task SendMessage(string user, string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", user, message, DateTime.Now);
        }

        public async Task SendEchoMessage(string user, string message)
        {
            // Echo the message back to the sender
            await Clients.Caller.SendAsync("ReceiveEchoMessage", "Server", $"Echo: {message}", DateTime.Now);
        }

        public async Task SendSettingsUpdate(string user, string settingsData)
        {
            await Clients.All.SendAsync("ReceiveSettingsUpdate", user, settingsData, DateTime.Now);
        }

        public async Task SendStatusUpdate(string user, string status, string additionalInfo = "")
        {
            await Clients.All.SendAsync("ReceiveStatusUpdate", user, status, additionalInfo, DateTime.Now);
        }

        public async Task SendRealTimeMessage(string user, string message, MessageType messageType = MessageType.Info)
        {
            await Clients.All.SendAsync("ReceiveRealTimeMessage", user, message, messageType.ToString(), DateTime.Now);
        }

        public override async Task OnConnectedAsync()
        {
            await Clients.All.SendAsync("UserConnected", Context.ConnectionId, DateTime.Now);
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            await Clients.All.SendAsync("UserDisconnected", Context.ConnectionId, DateTime.Now);
            await base.OnDisconnectedAsync(exception);
        }
    }
}
