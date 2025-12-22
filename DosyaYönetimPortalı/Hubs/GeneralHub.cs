using Microsoft.AspNetCore.SignalR;

namespace DosyaYönetimPortalı.Hubs
{
    public class GeneralHub : Hub
    {
        public async Task SendMessage(string user, string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }
    }
}