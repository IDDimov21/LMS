using LMS.Models;
using LMS.DAL.Repositories;

namespace LMS.BLL.Services;

public interface IChatService
{
    Task<IEnumerable<ChatListItemViewModel>> GetUserChatsAsync(int userId);
    Task<Chat?> GetOrCreateChatAsync(int userId1, int userId2);
    Task<Chat?> CreateChatWithUserAsync(int currentUserId, string otherUserEmail);
    Task<IEnumerable<MessageViewModel>> GetChatMessagesAsync(int chatId, int currentUserId);
    Task<Message> SendMessageAsync(int chatId, int senderId, string content);
    Task MarkMessagesAsReadAsync(int chatId, int userId);
    Task<int> GetUnreadMessageCountAsync(int userId);
    Task<bool> DeleteChatAsync(int chatId, int userId);
}

public class ChatService : IChatService
{
    private readonly IChatRepository _chatRepository;
    private readonly IMessageRepository _messageRepository;
    private readonly IUserRepository _userRepository;

    public ChatService(IChatRepository chatRepository, IMessageRepository messageRepository, IUserRepository userRepository)
    {
        _chatRepository = chatRepository;
        _messageRepository = messageRepository;
        _userRepository = userRepository;
    }

    public async Task<IEnumerable<ChatListItemViewModel>> GetUserChatsAsync(int userId)
    {
        var chats = await _chatRepository.GetUserChatsAsync(userId);
        var chatViewModels = new List<ChatListItemViewModel>();

        foreach (var chat in chats)
        {
            var otherUser = chat.User1Id == userId ? await _userRepository.GetByIdAsync(chat.User2Id) : await _userRepository.GetByIdAsync(chat.User1Id);
            if (otherUser == null) continue;

            var messages = await _messageRepository.GetChatMessagesAsync(chat.Id);
            var lastMessage = messages.LastOrDefault();
            var unreadMessages = messages.Where(m => m.SenderId != userId && !m.IsRead).ToList();

            chatViewModels.Add(new ChatListItemViewModel
            {
                Id = chat.Id,
                OtherUserId = otherUser.Id,
                OtherUserName = otherUser.Name,
                OtherUserEmail = otherUser.Email,
                OtherUserProfilePicture = otherUser.ProfilePicturePath,
                LastMessage = lastMessage?.Content ?? "No messages yet",
                LastMessageAt = lastMessage?.SentAt ?? chat.CreatedAt,
                HasUnreadMessages = unreadMessages.Any(),
                UnreadCount = unreadMessages.Count
            });
        }

        return chatViewModels;
    }

    public async Task<Chat?> GetOrCreateChatAsync(int userId1, int userId2)
    {
        var existingChat = await _chatRepository.GetChatBetweenUsersAsync(userId1, userId2);
        if (existingChat != null)
            return existingChat;

        return await _chatRepository.CreateChatAsync(userId1, userId2);
    }

    public async Task<Chat?> CreateChatWithUserAsync(int currentUserId, string otherUserEmail)
    {
        var users = await _userRepository.GetAllAsync();
        var otherUser = users.FirstOrDefault(u => 
            u.Email.Equals(otherUserEmail, StringComparison.OrdinalIgnoreCase) && 
            u.Id != currentUserId);
        
        if (otherUser == null)
            return null;

        return await GetOrCreateChatAsync(currentUserId, otherUser.Id);
    }

    public async Task<IEnumerable<MessageViewModel>> GetChatMessagesAsync(int chatId, int currentUserId)
    {
        var messages = await _messageRepository.GetChatMessagesAsync(chatId);
        var messageViewModels = new List<MessageViewModel>();

        foreach (var message in messages)
        {
            var sender = await _userRepository.GetByIdAsync(message.SenderId);
            if (sender == null) continue;

            messageViewModels.Add(new MessageViewModel
            {
                Id = message.Id,
                SenderId = message.SenderId,
                SenderName = sender.Name,
                SenderProfilePicture = sender.ProfilePicturePath,
                Content = message.Content,
                SentAt = message.SentAt,
                IsRead = message.IsRead,
                IsFromCurrentUser = message.SenderId == currentUserId
            });
        }

        return messageViewModels;
    }

    public async Task<Message> SendMessageAsync(int chatId, int senderId, string content)
    {
        var message = new Message
        {
            ChatId = chatId,
            SenderId = senderId,
            Content = content,
            SentAt = DateTime.UtcNow
        };

        var savedMessage = await _messageRepository.AddAsync(message);
        await _messageRepository.SaveAsync();

        // Update chat's last message time
        var chat = await _chatRepository.GetByIdAsync(chatId);
        if (chat != null)
        {
            chat.LastMessageAt = DateTime.UtcNow;
            await _chatRepository.UpdateAsync(chat);
            await _chatRepository.SaveAsync();
        }

        return savedMessage;
    }

    public async Task MarkMessagesAsReadAsync(int chatId, int userId)
    {
        await _messageRepository.MarkMessagesAsReadAsync(chatId, userId);
    }

    public async Task<int> GetUnreadMessageCountAsync(int userId)
    {
        var unreadMessages = await _messageRepository.GetUnreadMessagesAsync(userId);
        return unreadMessages.Count();
    }

    public async Task<bool> DeleteChatAsync(int chatId, int userId)
    {
        var chat = await _chatRepository.GetByIdAsync(chatId);
        if (chat == null || (chat.User1Id != userId && chat.User2Id != userId))
        {
            return false; // Chat doesn't exist or user doesn't have permission
        }

        // Delete all messages in the chat first
        var messages = await _messageRepository.GetChatMessagesAsync(chatId);
        var messagesList = messages.ToList();
        foreach (var message in messagesList)
        {
            await _messageRepository.DeleteAsync(message.Id);
        }
        await _messageRepository.SaveAsync();

        // Delete the chat
        var result = await _chatRepository.DeleteAsync(chatId);
        if (result)
        {
            await _chatRepository.SaveAsync();
        }

        return result;
    }
}
