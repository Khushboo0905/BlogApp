using Blog.Web.Models.ViewModels;
using Blog.Web.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Blog.Web.Controllers
{
    public class NewsletterController : Controller
    {
        private readonly INewsletterRepository _newsletterRepository;

        public NewsletterController(INewsletterRepository newsletterRepository)
        {
            _newsletterRepository = newsletterRepository;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Subscribe(NewsletterSubscribeRequest request, string? returnUrl)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Enter a valid email address.";
                return RedirectToLocal(returnUrl);
            }

            var result = await _newsletterRepository.SubscribeAsync(request.Email);
            TempData[result.Succeeded ? "SuccessMessage" : "ErrorMessage"] = result.Message;
            return RedirectToLocal(returnUrl);
        }

        [HttpGet]
        public IActionResult Unsubscribe(string? email)
        {
            return View(new NewsletterSubscribeRequest { Email = email ?? string.Empty });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unsubscribe(NewsletterSubscribeRequest request)
        {
            if (!ModelState.IsValid)
            {
                return View(request);
            }

            var result = await _newsletterRepository.UnsubscribeAsync(request.Email);
            ViewBag.Message = result.Message;
            ViewBag.Succeeded = result.Succeeded;
            return View(request);
        }

        private IActionResult RedirectToLocal(string? returnUrl)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }
    }
}
