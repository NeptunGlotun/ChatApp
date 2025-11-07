using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;

namespace ChatApp.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        private static Dictionary<string, UserInfo> _users = new();

        public async Task Announce(string username, object publicKeyJwk)
        {
            var connId = Context.ConnectionId;
            _users[connId] = new UserInfo
            {
                ConnectionId = connId,
                Username = username,
                PublicKeyJwk = publicKeyJwk
            };

            // Надіслати список всім
            await Clients.All.SendAsync("UsersSnapshot", _users.Values.ToList());

            // Сповістити про нового користувача
            await Clients.Others.SendAsync("UserJoined", _users[connId]);
        }

        public async Task SendMessage(MessagePayload payload)
        {
            await Clients.All.SendAsync("ReceiveMessage", payload);
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var connId = Context.ConnectionId;
            _users.Remove(connId);
            await Clients.Others.SendAsync("UserLeft", connId);
            await base.OnDisconnectedAsync(exception);
        }
    }

    public class UserInfo
    {
        public string ConnectionId { get; set; }
        public string Username { get; set; }
        public object PublicKeyJwk { get; set; }
    }

    public class MessagePayload
    {
        public string Sender { get; set; }
        public string Text { get; set; }
        public long Ts { get; set; }
        public string SigB64 { get; set; }
        public Dictionary<string, string> WrappedKeys { get; set; }
    }
}