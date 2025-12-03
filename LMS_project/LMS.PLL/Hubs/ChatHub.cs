using Microsoft.AspNetCore.SignalR;
using LMS.Models;

namespace LMS.PLL.Hubs;

public class ChatHub : Hub
{
    public async Task JoinChat(int chatId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"Chat_{chatId}");
    }

    public async Task LeaveChat(int chatId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Chat_{chatId}");
    }

    public async Task SendMessage(int chatId, int senderId, string senderName, string? senderProfilePicture, string content)
    {
        var messageData = new
        {
            ChatId = chatId,
            SenderId = senderId,
            SenderName = senderName,
            SenderProfilePicture = senderProfilePicture,
            Content = content,
            SentAt = DateTime.UtcNow,
            IsFromCurrentUser = false // Will be determined on client side
        };

        await Clients.Group($"Chat_{chatId}").SendAsync("ReceiveMessage", messageData);
    }

    public async Task UpdateChatList(int userId)
    {
        await Clients.All.SendAsync("UpdateChatList", userId);
    }
}
