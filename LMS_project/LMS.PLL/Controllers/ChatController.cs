using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using LMS.BLL.Services;
using LMS.PLL.ViewModels;
using LMS.PLL.Filters;
using LMS.PLL.Hubs;
using LMS.Models;
using LMS.DAL.Repositories;

namespace LMS.PLL.Controllers;

[AuthorizeRole("Student", "Teacher")]
public class ChatController : Controller
{
    private readonly IChatService _chatService;
    private readonly IUserRepository _userRepository;
    private readonly IHubContext<ChatHub> _hubContext;

    public ChatController(IChatService chatService, IUserRepository userRepository, IHubContext<ChatHub> hubContext)
    {
        _chatService = chatService;
        _userRepository = userRepository;
        _hubContext = hubContext;
    }

    public async Task<IActionResult> Index()
    {
        var userIdString = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out var userId))
        {
            return RedirectToAction("Login", "Account");
        }

        var chats = await _chatService.GetUserChatsAsync(userId);
        var unreadCount = await _chatService.GetUnreadMessageCountAsync(userId);

        var viewModel = new ChatIndexViewModel
        {
            Chats = chats.ToList(),
            UnreadCount = unreadCount
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Chat(int id)
    {
        try
        {
            var userIdString = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out var userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var chat = await _chatService.GetOrCreateChatAsync(userId, id);
            if (chat == null)
            {
                return NotFound();
            }

            var otherUser = chat.User1Id == userId ? await _userRepository.GetByIdAsync(chat.User2Id) : await _userRepository.GetByIdAsync(chat.User1Id);
            if (otherUser == null)
            {
                return NotFound();
            }

            // Mark messages as read
            await _chatService.MarkMessagesAsReadAsync(chat.Id, userId);

            var messages = await _chatService.GetChatMessagesAsync(chat.Id, userId);

            var viewModel = new ChatViewModel
            {
                Id = chat.Id,
                OtherUserId = otherUser.Id,
                OtherUserName = otherUser.Name,
                OtherUserEmail = otherUser.Email,
                OtherUserProfilePicture = otherUser.ProfilePicturePath,
                Messages = messages.ToList()
            };

            ViewBag.CurrentUserId = userId;
            return View(viewModel);
        }
        catch (Exception ex)
        {
            // Log the exception for debugging
            return BadRequest($"Error opening chat: {ex.Message}");
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreateChat(CreateChatViewModel model)
    {
        var userIdString = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out var userId))
        {
            return RedirectToAction("Login", "Account");
        }

        if (!ModelState.IsValid)
        {
            var chats = await _chatService.GetUserChatsAsync(userId);
            var unreadCount = await _chatService.GetUnreadMessageCountAsync(userId);
            var viewModel = new ChatIndexViewModel
            {
                Chats = chats.ToList(),
                UnreadCount = unreadCount
            };
            return View("Index", viewModel);
        }

        var chat = await _chatService.CreateChatWithUserAsync(userId, model.Email);
        if (chat == null)
        {
            ModelState.AddModelError("Email", "User with this email not found.");
            var chats = await _chatService.GetUserChatsAsync(userId);
            var unreadCount = await _chatService.GetUnreadMessageCountAsync(userId);
            var viewModel = new ChatIndexViewModel
            {
                Chats = chats.ToList(),
                UnreadCount = unreadCount
            };
            return View("Index", viewModel);
        }

        var otherUserId = chat.User1Id == userId ? chat.User2Id : chat.User1Id;
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> SendMessage(int chatId, string content)
    {
        var userIdString = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out var userId))
        {
            return Json(new { success = false, message = "User not authenticated" });
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            return Json(new { success = false, message = "Message content cannot be empty" });
        }

        var message = await _chatService.SendMessageAsync(chatId, userId, content);
        var sender = await _userRepository.GetByIdAsync(userId);

        if (sender != null)
        {
            await _hubContext.Clients.Group($"Chat_{chatId}").SendAsync("ReceiveMessage", new
            {
                ChatId = chatId,
                SenderId = userId,
                SenderName = sender.Name,
                SenderProfilePicture = sender.ProfilePicturePath,
                Content = content,
                SentAt = message.SentAt,
                IsFromCurrentUser = true
            });
        }

        return Json(new { success = true, messageId = message.Id });
    }

    [HttpGet]
    public async Task<IActionResult> SearchUsers(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return Json(new List<object>());
        }

        var users = await _userRepository.GetAllAsync();
        var currentUserIdString = HttpContext.Session.GetString("UserId");
        var currentUserId = int.Parse(currentUserIdString ?? "0");

        var matchingUsers = users
            .Where(u => u.Email.Contains(email, StringComparison.OrdinalIgnoreCase) && u.Id != currentUserId)
            .Take(5)
            .Select(u => new
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                ProfilePicture = u.ProfilePicturePath
            });

        return Json(matchingUsers);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteChat(int chatId)
    {
        var userIdString = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out var userId))
        {
            return Json(new { success = false, message = "User not authenticated" });
        }

        var result = await _chatService.DeleteChatAsync(chatId, userId);
        return Json(new { success = result, message = result ? "Chat deleted successfully" : "Failed to delete chat" });
    }
}
