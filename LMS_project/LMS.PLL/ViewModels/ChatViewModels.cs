using LMS.Models;
using System.ComponentModel.DataAnnotations;

namespace LMS.PLL.ViewModels;

public class ChatIndexViewModel
{
    public List<ChatListItemViewModel> Chats { get; set; } = new();
    public int UnreadCount { get; set; }
}

public class ChatViewModel
{
    public int Id { get; set; }
    public int OtherUserId { get; set; }
    public string OtherUserName { get; set; } = string.Empty;
    public string OtherUserEmail { get; set; } = string.Empty;
    public string? OtherUserProfilePicture { get; set; }
    public List<MessageViewModel> Messages { get; set; } = new();
}

public class CreateChatViewModel
{
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string Email { get; set; } = string.Empty;
}
