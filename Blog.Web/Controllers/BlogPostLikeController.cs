using System.Security.Claims;
using Blog.Web.Helpers;
using Blog.Web.Models.Domain;
using Blog.Web.Models.ViewModels;
using Blog.Web.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Blog.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogPostLikeController : ControllerBase
    {
        private readonly IBlogPostLikeRepository _blogPostLikeRepository;
        private readonly IBlogPostRepository _blogPostRepository;

        public BlogPostLikeController(IBlogPostLikeRepository blogPostLikeRepository, IBlogPostRepository blogPostRepository)
        {
            _blogPostLikeRepository = blogPostLikeRepository;
            _blogPostRepository = blogPostRepository;
        }

        [HttpPost]
        [Authorize]
        [Route("add")]
        public async Task<IActionResult> AddLike([FromBody] AddLikeRequest addLikeRequest)
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdValue) || !Guid.TryParse(userIdValue, out var userId))
            {
                return Unauthorized();
            }

            var blogPost = await _blogPostRepository.GetAsync(addLikeRequest.BlogPostId);
            if (blogPost == null || !BlogPostAccess.IsPublic(blogPost))
            {
                return NotFound();
            }

            var model = new BlogPostLike
            {
                BlogPostId = addLikeRequest.BlogPostId,
                UserId = userId
            };

            await _blogPostLikeRepository.AddLikeForBlog(model);
            return Ok();
        }

        [HttpGet]
        [AllowAnonymous]
        [Route("{blogPostId:Guid}/totalLikes")]
        public async Task<IActionResult> GetTotalLikesForBlog([FromRoute] Guid blogPostId)
        {
            var totalLikes = await _blogPostLikeRepository.GetTotalLikes(blogPostId);
            return Ok(totalLikes);
        }
    }
}
