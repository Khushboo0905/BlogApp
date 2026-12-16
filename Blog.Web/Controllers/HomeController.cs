using Blog.Web.Models;
using Blog.Web.Models.ViewModels;
using Blog.Web.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Blog.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IBlogPostRepository _blogPostRepository;
        private readonly ITagRepository _tagRepository;

        public HomeController(ILogger<HomeController> logger, IBlogPostRepository blogPostRepository, ITagRepository tagRepository)
        {
            _logger = logger;
            _blogPostRepository = blogPostRepository;
            _tagRepository = tagRepository;
        }

        public async Task<IActionResult> Index(
            string? search,
            string? author,
            string? sort,
            DateTime? fromDate,
            DateTime? toDate,
            int page = 1,
            int pageSize = BlogPostSearchRequest.DefaultPageSize,
            [FromQuery] Guid[]? categoryIds = null)
        {
            var filters = new BlogPostSearchRequest
            {
                Search = search,
                Author = author,
                Sort = sort,
                FromDate = fromDate,
                ToDate = toDate,
                Page = page,
                PageSize = pageSize,
                CategoryIds = categoryIds?.ToList() ?? new List<Guid>(),
                PublicOnly = true
            };

            var blogPosts = await _blogPostRepository.SearchAsync(filters);
            var tags = await _tagRepository.GetAllAsync();
            var authors = await _blogPostRepository.GetAuthorNamesAsync(publicOnly: true);
            var featured = page == 1 ? await _blogPostRepository.GetFeaturedAsync() : null;

            var model = new HomeViewModel
            {
                BlogPosts = blogPosts,
                Featured = featured,
                Tags = tags,
                Authors = authors,
                Filters = filters
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
