using System.Text;
using Blog.Web.Models.ViewModels;
using Blog.Web.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Blog.Web.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class AdminNewsletterController : Controller
    {
        private readonly INewsletterRepository _newsletterRepository;

        public AdminNewsletterController(INewsletterRepository newsletterRepository)
        {
            _newsletterRepository = newsletterRepository;
        }

        [HttpGet]
        public async Task<IActionResult> List(int page = 1)
        {
            var subscribers = await _newsletterRepository.ListAsync(page, pageSize: 20);
            return View(subscribers);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unsubscribe(string email)
        {
            var result = await _newsletterRepository.UnsubscribeAsync(email);
            TempData[result.Succeeded ? "SuccessMessage" : "ErrorMessage"] = result.Message;
            return RedirectToAction(nameof(List));
        }

        [HttpGet]
        public async Task<IActionResult> Export()
        {
            var subscribers = await _newsletterRepository.GetAllAsync();
            var builder = new StringBuilder();
            builder.AppendLine("Email,SubscriptionDateUtc,IsSubscribed,UnsubscribeDateUtc");

            foreach (var subscriber in subscribers)
            {
                builder.Append(Escape(subscriber.Email));
                builder.Append(',');
                builder.Append(subscriber.SubscriptionDate.ToString("o"));
                builder.Append(',');
                builder.Append(subscriber.IsSubscribed ? "true" : "false");
                builder.Append(',');
                builder.AppendLine(subscriber.UnsubscribeDate?.ToString("o") ?? "");
            }

            var bytes = Encoding.UTF8.GetBytes(builder.ToString());
            return File(bytes, "text/csv", "newsletter-subscribers.csv");
        }

        private static string Escape(string value)
        {
            if (value.Contains('"') || value.Contains(',') || value.Contains('\n'))
            {
                return $"\"{value.Replace("\"", "\"\"")}\"";
            }

            return value;
        }
    }
}
