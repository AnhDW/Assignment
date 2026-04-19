using Microsoft.AspNetCore.SignalR;
using WebApp.API.Entities;
using WebApp.API.Extensions;
using WebApp.API.Services.IServices;

namespace WebApp.API.SignalR
{
    public sealed class ChatHub : Hub
    {
        private readonly IUserService _userService;
        private readonly IChatService _chatService;

        public ChatHub(IUserService userService, IChatService chatService)
        {
            _userService = userService;
            _chatService = chatService;
        }

        public async Task SendMessage(string userId, string message)
        {
            if (!string.IsNullOrEmpty(userId))
            {
                await Clients.Group(userId).SendAsync("ReceiveMessage", message);
            }
        }
        public override async Task OnConnectedAsync()
        {
            var user = await _userService.GetUserById(Context.User!.GetUserId());
            if (user == null)
            {
                await base.OnConnectedAsync();
            }
            await Groups.AddToGroupAsync(Context.ConnectionId, user!.Id);
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var user = await _userService.GetUserById(Context.User!.GetUserId());
            if (user == null)
            {
                await base.OnDisconnectedAsync(exception);
            }
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, user!.Id);
        }
    }
}
