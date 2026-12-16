using Blog.Web.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Blog.Web.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class AdminDashboardController : Controller
    {
        private readonly IBlogPostRepository _blogPostRepository;
        private readonly INewsletterRepository _newsletterRepository;

        public AdminDashboardController(IBlogPostRepository blogPostRepository, INewsletterRepository newsletterRepository)
        {
            _blogPostRepository = blogPostRepository;
            _newsletterRepository = newsletterRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var stats = await _blogPostRepository.GetDashboardStatsAsync();
            stats.SubscriberCount = await _newsletterRepository.CountAllAsync();
            stats.ActiveSubscribers = await _newsletterRepository.CountActiveAsync();
            return View(stats);
        }
    }
}
