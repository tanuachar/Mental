using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MentalHealthSupportSystem.Data;
using MentalHealthSupportSystem.Models.Entities;
using System.Linq;

namespace MentalHealthSupportSystem.Controllers
{
    public class ChatController : Controller
    {
        private readonly MentalHealthDbContext _context;

        public ChatController(MentalHealthDbContext context)
        {
            _context = context;
        }

        // 🔹 Load chat page
        public async Task<IActionResult> CrisisChat()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Account");

            var messages = await _context.ChatMessages
                .Where(m => m.UserId == userId.Value)
                .OrderBy(m => m.MessageTime)
                .ToListAsync();

            return View(messages);
        }

        // 🔹 Send message
        [HttpPost]
        public async Task<IActionResult> SendMessage(string message, bool isUrgent = false)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return Json(new { success = false, error = "Not logged in" });

            if (string.IsNullOrWhiteSpace(message))
                return Json(new { success = false, error = "Message cannot be empty" });

            var user = await _context.Users.FindAsync(userId.Value);

            // 👇 Get user name
            string userName = user != null
                ? $"{user.FirstName} {user.LastName}"
                : "User";

            // 🤖 Bot response (NEW METHOD)
            string botResponse = GetAIResponse(message, userName);

            var chatMessage = new ChatMessage
            {
                UserId = userId.Value,
                Message = message,
                IsUrgent = isUrgent,
                Response = botResponse,
                MessageTime = DateTime.Now
            };

            _context.ChatMessages.Add(chatMessage);
            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                messageId = chatMessage.MessageId,
                response = botResponse,
                time = chatMessage.MessageTime.ToString("HH:mm")
            });
        }

        // 🤖 NEW CHATBOT LOGIC (NO API)
        private string GetAIResponse(string message, string userName)
{
    string msg = message.ToLower();

    // 🚨 CRISIS / URGENT HELP
    if (msg.Contains("suicide") || msg.Contains("kill myself") || msg.Contains("want to die"))
    {
        return $"I'm really concerned about you, {userName} 💙\n\n" +
               "📞 Please contact immediately:\n" +
               "AASRA (India): +91-9820466726\n" +
               "Kiran Helpline: 1800-599-0019\n\n" +
               "You are not alone.";
    }

    // ❗ BAD / CONNECT / HELP → PROFESSIONAL
    if (msg.Contains("bad") || msg.Contains("connect") || msg.Contains("doctor") || msg.Contains("help"))
    {
        return $"I'm here for you, {userName} 💙\n\n" +
               "It would really help to speak with a professional.\n\n" +
               "📞 You can contact:\n" +
               "Kiran Mental Health Helpline: 1800-599-0019\n" +
               "AASRA: +91-9820466726";
    }

    // 👋 GREETING
    if (msg.Contains("hi") || msg.Contains("hello") || msg.Contains("hey"))
    {
        return $"Hi {userName}! 😊 How are you feeling today?";
    }

    // 😢 SAD
    if (msg.Contains("sad") || msg.Contains("depressed"))
    {
        return $"I'm sorry you're feeling this way, {userName} 💙 I'm here to listen.";
    }

    // 😰 STRESS
    if (msg.Contains("stress") || msg.Contains("anxiety"))
    {
        return $"That sounds overwhelming, {userName} 😔 Try taking a deep breath.";
    }

    // ❤️ LONELY
    if (msg.Contains("lonely"))
    {
        return $"You're not alone, {userName} 🤍 I'm here with you.";
    }

    // 🔄 DEFAULT
    return $"I understand, {userName}. If things feel tough, talking to a professional can really help 💙";
}
    }
}