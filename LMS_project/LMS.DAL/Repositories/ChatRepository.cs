using LMS.Models;
using System.Text.Json;

namespace LMS.DAL.Repositories;

public class ChatRepository : JsonRepository<Chat>, IChatRepository
{
    public ChatRepository() : base("chats.json") { }

    protected override int GetId(Chat entity)
    {
        return entity.Id;
    }

    protected override void SetId(Chat entity, int id)
    {
        entity.Id = id;
    }

    public async Task<IEnumerable<Chat>> GetUserChatsAsync(int userId)
    {
        var chats = await GetAllAsync();
        return chats.Where(c => c.User1Id == userId || c.User2Id == userId)
                   .OrderByDescending(c => c.LastMessageAt);
    }

    public async Task<Chat?> GetChatBetweenUsersAsync(int userId1, int userId2)
    {
        var chats = await GetAllAsync();
        return chats.FirstOrDefault(c => 
            (c.User1Id == userId1 && c.User2Id == userId2) ||
            (c.User1Id == userId2 && c.User2Id == userId1));
    }

    public async Task<Chat> CreateChatAsync(int userId1, int userId2)
    {
        var chat = new Chat
        {
            User1Id = userId1,
            User2Id = userId2,
            CreatedAt = DateTime.UtcNow,
            LastMessageAt = DateTime.UtcNow
        };

        var savedChat = await AddAsync(chat);
        await SaveAsync();
        return savedChat;
    }
}

public class MessageRepository : JsonRepository<Message>, IMessageRepository
{
    public MessageRepository() : base("messages.json") { }

    protected override int GetId(Message entity)
    {
        return entity.Id;
    }

    protected override void SetId(Message entity, int id)
    {
        entity.Id = id;
    }

    public async Task<IEnumerable<Message>> GetChatMessagesAsync(int chatId)
    {
        var messages = await GetAllAsync();
        return messages.Where(m => m.ChatId == chatId)
                      .OrderBy(m => m.SentAt);
    }

    public async Task<IEnumerable<Message>> GetUnreadMessagesAsync(int userId)
    {
        var messages = await GetAllAsync();
        return messages.Where(m => m.SenderId != userId && !m.IsRead);
    }

    public async Task MarkMessagesAsReadAsync(int chatId, int userId)
    {
        var messages = await GetAllAsync();
        var unreadMessages = messages.Where(m => m.ChatId == chatId && m.SenderId != userId && !m.IsRead).ToList();
        
        foreach (var message in unreadMessages)
        {
            message.IsRead = true;
            await UpdateAsync(message);
        }
        
        await SaveAsync();
    }
}
