using LMS.Models;

namespace LMS.DAL.Repositories;

public interface IChatRepository : IRepository<Chat>
{
    Task<IEnumerable<Chat>> GetUserChatsAsync(int userId);
    Task<Chat?> GetChatBetweenUsersAsync(int userId1, int userId2);
    Task<Chat> CreateChatAsync(int userId1, int userId2);
}

public interface IMessageRepository : IRepository<Message>
{
    Task<IEnumerable<Message>> GetChatMessagesAsync(int chatId);
    Task<IEnumerable<Message>> GetUnreadMessagesAsync(int userId);
    Task MarkMessagesAsReadAsync(int chatId, int userId);
}
