using System.Security.Claims;
using Blog.Web.Helpers;
using Blog.Web.Models.Domain;
using Blog.Web.Models.ViewModels;
using Blog.Web.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Blog.Web.Controllers
{
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class AdminBlogPostsController : Controller
    {
        private readonly ITagRepository _tagRepository;
        private readonly IBlogPostRepository _blogPostRepository;

        public AdminBlogPostsController(ITagRepository tagRepository, IBlogPostRepository blogPostRepository)
        {
            _tagRepository = tagRepository;
            _blogPostRepository = blogPostRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Add()
        {
            var model = new EditBlogPostRequest
            {
                Author = User.Identity?.Name,
                Visible = true,
                PublicationStatus = PublicationStatus.Draft,
                PublishedDate = DateTime.UtcNow
            };
            await PopulateTagsAsync(model);
            return View("Editor", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(EditBlogPostRequest request)
        {
            var saved = await SaveAsync(request, existing: null);
            if (saved == null)
            {
                await PopulateTagsAsync(request);
                return View("Editor", request);
            }

            TempData["SuccessMessage"] = SuccessMessage(saved.PublicationStatus);
            return RedirectToAction(nameof(List));
        }

        [HttpGet]
        public async Task<IActionResult> List(string? search, PublicationStatus? status, int page = 1, int pageSize = 10)
        {
            var request = new BlogPostSearchRequest
            {
                Search = search,
                Status = status,
                Page = page,
                PageSize = pageSize,
                Sort = "latest"
            };

            if (!BlogPostAccess.CanManageAll(User))
            {
                request.OwnerUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            }

            var posts = await _blogPostRepository.SearchAsync(request);
            ViewBag.Filters = request;
            return View(posts);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var blogPost = await _blogPostRepository.GetAsync(id);
            if (blogPost == null || !BlogPostAccess.CanManage(User, blogPost))
            {
                return NotFound();
            }

            var model = MapToRequest(blogPost);
            await PopulateTagsAsync(model);
            return View("Editor", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditBlogPostRequest request)
        {
            var existing = await _blogPostRepository.GetAsync(request.Id);
            if (existing == null || !BlogPostAccess.CanManage(User, existing))
            {
                return NotFound();
            }

            var saved = await SaveAsync(request, existing);
            if (saved == null)
            {
                await PopulateTagsAsync(request);
                return View("Editor", request);
            }

            TempData["SuccessMessage"] = SuccessMessage(saved.PublicationStatus);
            return RedirectToAction(nameof(List));
        }

        [HttpGet]
        public async Task<IActionResult> Preview(Guid id)
        {
            var blogPost = await _blogPostRepository.GetAsync(id);
            if (blogPost == null || !BlogPostAccess.CanManage(User, blogPost))
            {
                return NotFound();
            }

            var model = new BlogDetailsViewModel
            {
                Id = blogPost.Id,
                Heading = blogPost.Heading,
                PageTitle = blogPost.PageTitle,
                Content = blogPost.Content,
                Summary = blogPost.Summary,
                ShortDescription = blogPost.ShortDescription,
                FeaturedImageURL = blogPost.FeaturedImageURL,
                URLHandle = blogPost.URLHandle,
                PublishedDate = blogPost.PublishedDate,
                Author = blogPost.Author,
                Visible = blogPost.Visible,
                PublicationStatus = blogPost.PublicationStatus,
                ViewCount = blogPost.ViewCount,
                ReadingMinutes = ReadingTime.EstimateMinutes(blogPost.Content),
                IsPreview = true,
                Tags = blogPost.Tags ?? new List<Tag>(),
                Comments = Array.Empty<BlogComment>()
            };

            return View("~/Views/Blogs/Index.cshtml", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            var existing = await _blogPostRepository.GetAsync(id);
            if (existing == null || !BlogPostAccess.CanManage(User, existing))
            {
                return NotFound();
            }

            await _blogPostRepository.DeleteAsync(id);
            TempData["SuccessMessage"] = "Blog post deleted.";
            return RedirectToAction(nameof(List));
        }

        private async Task<BlogPost?> SaveAsync(EditBlogPostRequest request, BlogPost? existing)
        {
            ValidateEditor(request);
            if (!ModelState.IsValid)
            {
                return null;
            }

            var intent = request.Intent ?? "draft";
            var handle = SlugHelper.Slugify(string.IsNullOrWhiteSpace(request.URLHandle) ? request.Heading : request.URLHandle);
            if (await _blogPostRepository.UrlHandleExistsAsync(handle, existing?.Id))
            {
                handle = $"{handle}-{Guid.NewGuid().ToString("n")[..6]}";
            }

            var post = new BlogPost
            {
                Id = existing?.Id ?? Guid.Empty,
                Heading = request.Heading.Trim(),
                PageTitle = string.IsNullOrWhiteSpace(request.PageTitle) ? request.Heading.Trim() : request.PageTitle.Trim(),
                Content = request.Content ?? string.Empty,
                Summary = request.Summary?.Trim(),
                ShortDescription = request.ShortDescription ?? string.Empty,
                FeaturedImageURL = request.FeaturedImageURL ?? string.Empty,
                URLHandle = handle,
                Author = string.IsNullOrWhiteSpace(request.Author) ? User.Identity?.Name ?? "Author" : request.Author.Trim(),
                AuthorUserId = existing?.AuthorUserId ?? User.FindFirstValue(ClaimTypes.NameIdentifier),
                Tags = await SelectedTagsAsync(request.SelectedTags)
            };

            if (intent == "publish")
            {
                post.PublicationStatus = PublicationStatus.Published;
                post.Visible = true;
                post.ScheduledPublishUtc = null;
                post.PublishedDate = existing?.PublicationStatus == PublicationStatus.Published
                    ? existing.PublishedDate
                    : DateTime.UtcNow;
            }
            else if (intent == "schedule")
            {
                post.PublicationStatus = PublicationStatus.Scheduled;
                post.Visible = false;
                post.ScheduledPublishUtc = DateTime.SpecifyKind(request.ScheduledPublishUtc!.Value, DateTimeKind.Utc);
                post.PublishedDate = existing?.PublishedDate ?? DateTime.UtcNow;
            }
            else
            {
                post.PublicationStatus = PublicationStatus.Draft;
                post.Visible = false;
                post.ScheduledPublishUtc = null;
                post.PublishedDate = existing?.PublishedDate ?? DateTime.UtcNow;
            }

            if (existing == null)
            {
                return await _blogPostRepository.AddAsync(post);
            }

            return await _blogPostRepository.UpdateAsync(post);
        }

        private void ValidateEditor(EditBlogPostRequest request)
        {
            ModelState.Clear();
            var intent = (request.Intent ?? "draft").Trim().ToLowerInvariant();
            if (intent is not ("draft" or "publish" or "schedule"))
            {
                intent = "draft";
            }

            request.Intent = intent;

            if (string.IsNullOrWhiteSpace(request.Heading))
            {
                ModelState.AddModelError(nameof(request.Heading), "Heading is required.");
            }

            if (intent is "publish" or "schedule")
            {
                if (string.IsNullOrWhiteSpace(request.Content))
                {
                    ModelState.AddModelError(nameof(request.Content), "Content is required to publish.");
                }

                if (string.IsNullOrWhiteSpace(request.ShortDescription))
                {
                    ModelState.AddModelError(nameof(request.ShortDescription), "Short description is required to publish.");
                }

                if (string.IsNullOrWhiteSpace(request.Author))
                {
                    ModelState.AddModelError(nameof(request.Author), "Author is required to publish.");
                }

                if (string.IsNullOrWhiteSpace(request.FeaturedImageURL))
                {
                    ModelState.AddModelError(nameof(request.FeaturedImageURL), "A cover image is required to publish.");
                }
            }

            if (intent == "schedule")
            {
                if (request.ScheduledPublishUtc == null)
                {
                    ModelState.AddModelError(nameof(request.ScheduledPublishUtc), "Choose a future UTC date and time.");
                }
                else
                {
                    var scheduledUtc = DateTime.SpecifyKind(request.ScheduledPublishUtc.Value, DateTimeKind.Utc);
                    if (scheduledUtc <= DateTime.UtcNow)
                    {
                        ModelState.AddModelError(nameof(request.ScheduledPublishUtc), "Scheduled time must be in the future (UTC).");
                    }
                }
            }
        }

        private async Task<List<Tag>> SelectedTagsAsync(string[]? selectedTags)
        {
            var tags = new List<Tag>();
            foreach (var selectedTag in selectedTags ?? Array.Empty<string>())
            {
                if (!Guid.TryParse(selectedTag, out var tagId))
                {
                    continue;
                }

                var foundTag = await _tagRepository.GetAsync(tagId);
                if (foundTag != null)
                {
                    tags.Add(foundTag);
                }
            }

            return tags;
        }

        private async Task PopulateTagsAsync(EditBlogPostRequest model)
        {
            var tags = await _tagRepository.GetAllAsync();
            model.Tags = tags.Select(tag => new SelectListItem
            {
                Text = tag.DisplayName,
                Value = tag.Id.ToString()
            });
        }

        private static EditBlogPostRequest MapToRequest(BlogPost blogPost)
        {
            return new EditBlogPostRequest
            {
                Author = blogPost.Author,
                Content = blogPost.Content,
                Summary = blogPost.Summary,
                FeaturedImageURL = blogPost.FeaturedImageURL,
                Heading = blogPost.Heading,
                Id = blogPost.Id,
                PageTitle = blogPost.PageTitle,
                PublishedDate = blogPost.PublishedDate,
                ShortDescription = blogPost.ShortDescription,
                URLHandle = blogPost.URLHandle,
                Visible = blogPost.Visible,
                PublicationStatus = blogPost.PublicationStatus,
                ScheduledPublishUtc = blogPost.ScheduledPublishUtc,
                SelectedTags = blogPost.Tags?.Select(tag => tag.Id.ToString()).ToArray() ?? Array.Empty<string>()
            };
        }

        private static string SuccessMessage(PublicationStatus status)
        {
            return status switch
            {
                PublicationStatus.Published => "Blog post published.",
                PublicationStatus.Scheduled => "Blog post scheduled.",
                _ => "Draft saved."
            };
        }
    }
}
