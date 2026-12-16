using Blog.Web.Data;
using Blog.Web.Helpers;
using Blog.Web.Models.Domain;
using Blog.Web.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Blog.Web.Repositories
{
    public class BlogPostRepository : IBlogPostRepository
    {
        private readonly BlogDBContext _blogDBContext;

        public BlogPostRepository(BlogDBContext blogDBContext)
        {
            _blogDBContext = blogDBContext;
        }

        public async Task<BlogPost> AddAsync(BlogPost blogPost)
        {
            await _blogDBContext.AddAsync(blogPost);
            await _blogDBContext.SaveChangesAsync();
            return blogPost;
        }

        public async Task<BlogPost?> DeleteAsync(Guid id)
        {
            var blogPost = await _blogDBContext.BlogPosts.FindAsync(id);
            if (blogPost == null)
            {
                return null;
            }

            _blogDBContext.BlogPosts.Remove(blogPost);
            await _blogDBContext.SaveChangesAsync();
            return blogPost;
        }

        public async Task<IEnumerable<BlogPost>> GetAllAsync(string? searchQuery = null)
        {
            var query = _blogDBContext.BlogPosts.Include(x => x.Tags).AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                var term = searchQuery.Trim().ToLower();
                query = query.Where(x =>
                    x.Heading.ToLower().Contains(term) ||
                    x.PageTitle.ToLower().Contains(term) ||
                    x.ShortDescription.ToLower().Contains(term) ||
                    x.Content.ToLower().Contains(term) ||
                    x.Author.ToLower().Contains(term));
            }

            return await query.OrderByDescending(x => x.PublishedDate).ToListAsync();
        }

        public async Task<BlogPost?> GetAsync(Guid id)
        {
            return await _blogDBContext.BlogPosts.Include(x => x.Tags).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<BlogPost?> GetByUrlHandleAsync(string urlHandle)
        {
            return await _blogDBContext.BlogPosts.Include(x => x.Tags).FirstOrDefaultAsync(x => x.URLHandle == urlHandle);
        }

        public async Task<BlogPost?> UpdateAsync(BlogPost blogPost)
        {
            var existingBlogPost = await _blogDBContext.BlogPosts.Include(x => x.Tags).FirstOrDefaultAsync(x => x.Id == blogPost.Id);
            if (existingBlogPost == null)
            {
                return null;
            }

            existingBlogPost.Author = blogPost.Author;
            existingBlogPost.ShortDescription = blogPost.ShortDescription;
            existingBlogPost.PublishedDate = blogPost.PublishedDate;
            existingBlogPost.Visible = blogPost.Visible;
            existingBlogPost.FeaturedImageURL = blogPost.FeaturedImageURL;
            existingBlogPost.PageTitle = blogPost.PageTitle;
            existingBlogPost.Tags = blogPost.Tags;
            existingBlogPost.Heading = blogPost.Heading;
            existingBlogPost.URLHandle = blogPost.URLHandle;
            existingBlogPost.Content = blogPost.Content;
            existingBlogPost.PublicationStatus = blogPost.PublicationStatus;
            existingBlogPost.ScheduledPublishUtc = blogPost.ScheduledPublishUtc;
            await _blogDBContext.SaveChangesAsync();
            return existingBlogPost;
        }

        public async Task<PaginatedList<BlogPost>> SearchAsync(BlogPostSearchRequest request)
        {
            request.Normalize();
            var query = BuildFilteredQuery(request);

            query = request.Sort switch
            {
                "oldest" => query.OrderBy(post => post.PublishedDate),
                "popular" => query.OrderByDescending(post => post.ViewCount).ThenByDescending(post => post.PublishedDate),
                _ => query.OrderByDescending(post => post.PublishedDate)
            };

            return PaginatedList<BlogPost>.Create(query, request.Page, request.PageSize);
        }

        public Task<BlogPost?> GetFeaturedAsync()
        {
            return _blogDBContext.BlogPosts
                .AsNoTracking()
                .Include(post => post.Tags)
                .Where(post => post.PublicationStatus == PublicationStatus.Published && post.Visible)
                .OrderByDescending(post => post.ViewCount)
                .ThenByDescending(post => post.PublishedDate)
                .FirstOrDefaultAsync();
        }

        public async Task<IReadOnlyList<string>> GetAuthorNamesAsync(bool publicOnly)
        {
            var query = _blogDBContext.BlogPosts.AsNoTracking().AsQueryable();
            if (publicOnly)
            {
                query = query.Where(post => post.PublicationStatus == PublicationStatus.Published && post.Visible);
            }

            return await query
                .Select(post => post.Author)
                .Where(author => author != "")
                .Distinct()
                .OrderBy(author => author)
                .ToListAsync();
        }

        public async Task IncrementViewCountAsync(Guid id)
        {
            var post = await _blogDBContext.BlogPosts.FirstOrDefaultAsync(blogPost =>
                blogPost.Id == id &&
                blogPost.PublicationStatus == PublicationStatus.Published &&
                blogPost.Visible);

            if (post == null)
            {
                return;
            }

            post.ViewCount += 1;
            await _blogDBContext.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<string>> PublishDueScheduledAsync(DateTime utcNow, CancellationToken cancellationToken = default)
        {
            var duePosts = await _blogDBContext.BlogPosts
                .Where(post =>
                    post.PublicationStatus == PublicationStatus.Scheduled &&
                    post.ScheduledPublishUtc != null &&
                    post.ScheduledPublishUtc <= utcNow)
                .ToListAsync(cancellationToken);

            var published = new List<string>();
            foreach (var post in duePosts)
            {
                if (post.PublicationStatus != PublicationStatus.Scheduled || post.ScheduledPublishUtc == null || post.ScheduledPublishUtc > utcNow)
                {
                    continue;
                }

                post.PublicationStatus = PublicationStatus.Published;
                post.Visible = true;
                post.PublishedDate = post.ScheduledPublishUtc.Value;
                post.ScheduledPublishUtc = null;
                published.Add(post.Heading);
            }

            if (published.Count > 0)
            {
                await _blogDBContext.SaveChangesAsync(cancellationToken);
            }

            return published;
        }

        public async Task<BlogDashboardStats> GetDashboardStatsAsync()
        {
            var posts = _blogDBContext.BlogPosts.AsNoTracking();
            return new BlogDashboardStats
            {
                TotalPosts = await posts.CountAsync(),
                Published = await posts.CountAsync(post => post.PublicationStatus == PublicationStatus.Published),
                Drafts = await posts.CountAsync(post => post.PublicationStatus == PublicationStatus.Draft),
                Scheduled = await posts.CountAsync(post => post.PublicationStatus == PublicationStatus.Scheduled),
                TotalViews = await posts.SumAsync(post => (int?)post.ViewCount) ?? 0,
                RecentPosts = await _blogDBContext.BlogPosts
                    .AsNoTracking()
                    .Include(post => post.Tags)
                    .OrderByDescending(post => post.PublishedDate)
                    .Take(6)
                    .ToListAsync()
            };
        }

        public Task<bool> UrlHandleExistsAsync(string urlHandle, Guid? excludingId = null)
        {
            var query = _blogDBContext.BlogPosts.AsQueryable();
            if (excludingId.HasValue)
            {
                query = query.Where(post => post.Id != excludingId.Value);
            }

            return query.AnyAsync(post => post.URLHandle == urlHandle);
        }


        private IQueryable<BlogPost> BuildFilteredQuery(BlogPostSearchRequest request)
        {
            var query = _blogDBContext.BlogPosts
                .AsNoTracking()
                .Include(post => post.Tags)
                .AsQueryable();

            // Filter posts by owner
            if (!string.IsNullOrEmpty(request.OwnerUserId))
            {
                query = query.Where(post => post.AuthorUserId == request.OwnerUserId);
            }

            // Filter by publication status
            if (request.PublicOnly)
            {
                query = query.Where(post =>
                    post.PublicationStatus == PublicationStatus.Published &&
                    post.Visible);
            }
            else if (request.Status.HasValue)
            {
                query = query.Where(post =>
                    post.PublicationStatus == request.Status.Value);
            }

            // Search filter
            if (!string.IsNullOrEmpty(request.Search))
            {
                var term = request.Search.ToLower();

                query = query.Where(post =>
                    post.Heading.ToLower().Contains(term) ||
                    post.Content.ToLower().Contains(term) ||
                    post.ShortDescription.ToLower().Contains(term) ||
                    post.PageTitle.ToLower().Contains(term) ||
                    post.Author.ToLower().Contains(term));
            }

            if (!string.IsNullOrEmpty(request.Author))
            {
                var author = request.Author.ToLower();
                query = query.Where(post => post.Author.ToLower() == author);
            }

            if (request.CategoryIds.Count > 0)
            {
                var categoryIds = request.CategoryIds;
                query = query.Where(post =>
                    post.Tags.Any(tag => categoryIds.Contains(tag.Id)));
            }

            if (request.FromDate.HasValue)
            {
                var from = request.FromDate.Value.Date;
                query = query.Where(post => post.PublishedDate >= from);
            }

            if (request.ToDate.HasValue)
            {
                var toExclusive = request.ToDate.Value.Date.AddDays(1);
                query = query.Where(post => post.PublishedDate < toExclusive);
            }

            return query;
        }

    }
}
