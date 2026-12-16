using Blog.Web.Helpers;
using Blog.Web.Models.Domain;
using Blog.Web.Models.ViewModels;

namespace Blog.Web.Repositories
{
    public interface IBlogPostRepository
    {
        Task<IEnumerable<BlogPost>> GetAllAsync(string? searchQuery = null);

        Task<BlogPost?> GetAsync(Guid id);

        Task<BlogPost?> GetByUrlHandleAsync(string urlHandle);

        Task<BlogPost> AddAsync(BlogPost blogPost);

        Task<BlogPost?> UpdateAsync(BlogPost blogPost);

        Task<BlogPost?> DeleteAsync(Guid id);

        Task<PaginatedList<BlogPost>> SearchAsync(BlogPostSearchRequest request);

        Task<BlogPost?> GetFeaturedAsync();

        Task<IReadOnlyList<string>> GetAuthorNamesAsync(bool publicOnly);

        Task IncrementViewCountAsync(Guid id);

        Task<IReadOnlyList<string>> PublishDueScheduledAsync(DateTime utcNow, CancellationToken cancellationToken = default);

        Task<BlogDashboardStats> GetDashboardStatsAsync();

        Task<bool> UrlHandleExistsAsync(string urlHandle, Guid? excludingId = null);
    }
}
