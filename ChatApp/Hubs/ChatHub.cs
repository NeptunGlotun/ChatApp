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

            // Якщо користувач вже існує, це оновлення ключа
            bool isUpdate = _users.ContainsKey(connId);

            _users[connId] = new UserInfo
            {
                ConnectionId = connId,
                Username = username,
                PublicKeyJwk = publicKeyJwk
            };

            if (isUpdate)
            {
                // Повідомити всіх про оновлення ключа
                await Clients.Others.SendAsync("UserKeyUpdated", _users[connId]);
            }
            else
            {
                // Відправити повний список усім (включаючи нового користувача)
                await Clients.All.SendAsync("UsersSnapshot", _users.Values.ToList());

                // Повідомити інших про нового користувача
                await Clients.Others.SendAsync("UserJoined", _users[connId]);
            }
        }

        public async Task SendMessage(MessagePayload payload)
        {
            // Розсилаємо повідомлення всім
            await Clients.All.SendAsync("ReceiveMessage", payload);
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var connId = Context.ConnectionId;

            if (_users.ContainsKey(connId))
            {
                _users.Remove(connId);

                // Повідомити всіх про від'єднання
                await Clients.Others.SendAsync("UserLeft", connId);

                // Відправити оновлений список
                await Clients.All.SendAsync("UsersSnapshot", _users.Values.ToList());
            }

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

        // Індивідуальні підписи для кожного одержувача
        // Key: connectionId одержувача, Value: HMAC підпис у Base64
        public Dictionary<string, string> Signatures { get; set; }
    }
}