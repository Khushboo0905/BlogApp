using Blog.Web.Helpers;
using Blog.Web.Models.Domain;
using Blog.Web.Models.ViewModels;
using Blog.Web.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;


namespace Blog.Web.Controllers
{
    
    public class BlogsController : Controller
    {
        private readonly IBlogPostRepository  _blogPostRepository;
        private readonly IBlogPostLikeRepository _blogPostLikeRepository;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly IBlogPostCommentRepository _blogPostCommentRepository;
        private readonly UserManager<IdentityUser> _userManager;
        public BlogsController(IBlogPostRepository blogPostRepository, 
            IBlogPostLikeRepository blogPostLikeRepository,
            SignInManager<IdentityUser> signInManager,
            UserManager<IdentityUser> userManager,
            IBlogPostCommentRepository blogPostCommentRepository)
        {
            this._blogPostRepository = blogPostRepository;
            this._blogPostLikeRepository = blogPostLikeRepository;
            this._signInManager = signInManager;
            this._blogPostCommentRepository = blogPostCommentRepository;
            this._userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string urlHandle)
        {
            var blogPost = await _blogPostRepository.GetByUrlHandleAsync(urlHandle);
            if (blogPost == null || !BlogPostAccess.IsPublic(blogPost))
            {
                Response.StatusCode = StatusCodes.Status404NotFound;
                return View("NotFound");
            }

            var liked = false;
            var blogDetailsViewModel = new BlogDetailsViewModel();

            if (blogPost != null)
            {
                var totalLikes = await _blogPostLikeRepository.GetTotalLikes(blogPost.Id);

                if(_signInManager.IsSignedIn(User))
                {
                   var LikesForBlog = await _blogPostLikeRepository.GetLikesForBlog(blogPost.Id);

                    var userId = _signInManager.UserManager.GetUserId(User);
                    if(userId != null )
                    {
                        var likeFromUser = LikesForBlog.FirstOrDefault(x=>x.UserId == Guid.Parse(userId));
                        liked = likeFromUser != null;
                    }

                }


                //Get comments for blog post
                var blogCommentsDomainModel = await _blogPostCommentRepository.GetCommentsByIdAsync(blogPost.Id);

                var blogCommentsForView = new List<BlogComment>();

                foreach (var blogComment in blogCommentsDomainModel)
                {
                    blogCommentsForView.Add(new BlogComment
                    {
                        Description = blogComment.Description,
                        CreatedDate = blogComment.CreatedDate,
                        Username = (await _userManager.FindByIdAsync(blogComment.UserId.ToString()))?.UserName
                    });

            }


            blogDetailsViewModel = new BlogDetailsViewModel
                {
                    Id = blogPost.Id,
                    Heading = blogPost.Heading,
                    PageTitle = blogPost.PageTitle,
                    Content = blogPost.Content,
                    ShortDescription = blogPost.ShortDescription,
                    FeaturedImageURL = blogPost.FeaturedImageURL,
                    URLHandle = blogPost.URLHandle,
                    PublishedDate = blogPost.PublishedDate,
                    Author = blogPost.Author,
                    Visible = blogPost.Visible,
                    PublicationStatus = blogPost.PublicationStatus,
                    ViewCount = blogPost.ViewCount,
                    ReadingMinutes = ReadingTime.EstimateMinutes(blogPost.Content),
                    Tags = blogPost.Tags ?? new List<Tag>(),
                    TotalLikes = totalLikes,
                    liked = liked,
                   Comments = blogCommentsForView
                };

                await _blogPostRepository.IncrementViewCountAsync(blogPost.Id);
            }
            return View(blogDetailsViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Index(BlogDetailsViewModel blogDetailsViewModel)
        {
            if(_signInManager.IsSignedIn(User))
            {
                var existingPost = await _blogPostRepository.GetAsync(blogDetailsViewModel.Id);
                if (existingPost == null || !BlogPostAccess.IsPublic(existingPost))
                {
                    return NotFound();
                }

                var domainModel = new BlogPostComment
                {
                    BlogPostId = blogDetailsViewModel.Id,
                    Description = blogDetailsViewModel.CommentDescription,
                    UserId = Guid.Parse(_userManager.GetUserId(User)),
                    CreatedDate = DateTime.UtcNow
                };

                await _blogPostCommentRepository.AddAsync(domainModel);
                return RedirectToAction("Index","Blogs",
                    new {urlHandle=blogDetailsViewModel.URLHandle });
            }

            return View();

        }


    }
}
