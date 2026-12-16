using Blog.Web.Data;
using Blog.Web.Helpers;
using Blog.Web.Models.Domain;
using Blog.Web.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Blog.Web.Repositories
{
    public class NewsletterRepository : INewsletterRepository
    {
        private readonly BlogDBContext _blogDBContext;

        public NewsletterRepository(BlogDBContext blogDBContext)
        {
            _blogDBContext = blogDBContext;
        }

        public async Task<SubscriptionResult> SubscribeAsync(string email)
        {
            var normalized = Normalize(email);
            var existing = await _blogDBContext.NewsletterSubscribers
                .FirstOrDefaultAsync(subscriber => subscriber.Email == normalized);

            if (existing != null && existing.IsSubscribed)
            {
                return new SubscriptionResult(false, "That email is already subscribed.");
            }

            if (existing != null)
            {
                existing.IsSubscribed = true;
                existing.SubscriptionDate = DateTime.UtcNow;
                existing.UnsubscribeDate = null;
            }
            else
            {
                await _blogDBContext.NewsletterSubscribers.AddAsync(new NewsletterSubscriber
                {
                    Email = normalized,
                    SubscriptionDate = DateTime.UtcNow,
                    IsSubscribed = true
                });
            }

            try
            {
                await _blogDBContext.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return new SubscriptionResult(false, "That email is already subscribed.");
            }

            return new SubscriptionResult(true, "You are subscribed. Email delivery is not configured yet, so this only saves your address.");
        }

        public async Task<SubscriptionResult> UnsubscribeAsync(string email)
        {
            var normalized = Normalize(email);
            var existing = await _blogDBContext.NewsletterSubscribers
                .FirstOrDefaultAsync(subscriber => subscriber.Email == normalized);

            if (existing == null)
            {
                return new SubscriptionResult(false, "That email is not on the list.");
            }

            if (!existing.IsSubscribed)
            {
                return new SubscriptionResult(true, "That email is already unsubscribed.");
            }

            existing.IsSubscribed = false;
            existing.UnsubscribeDate = DateTime.UtcNow;
            await _blogDBContext.SaveChangesAsync();
            return new SubscriptionResult(true, "You have been unsubscribed.");
        }

        public Task<PaginatedList<NewsletterSubscriber>> ListAsync(int page, int pageSize)
        {
            if (page < 1)
            {
                page = 1;
            }

            if (pageSize < 1)
            {
                pageSize = 20;
            }

            if (pageSize > BlogPostSearchRequest.MaxPageSize)
            {
                pageSize = BlogPostSearchRequest.MaxPageSize;
            }

            var query = _blogDBContext.NewsletterSubscribers
                .AsNoTracking()
                .OrderByDescending(subscriber => subscriber.SubscriptionDate);

            return PaginatedList<NewsletterSubscriber>.CreateAsync(query, page, pageSize);
        }

        public async Task<IReadOnlyList<NewsletterSubscriber>> GetAllAsync()
        {
            return await _blogDBContext.NewsletterSubscribers
                .AsNoTracking()
                .OrderByDescending(subscriber => subscriber.SubscriptionDate)
                .ToListAsync();
        }

        public Task<int> CountActiveAsync()
        {
            return _blogDBContext.NewsletterSubscribers.CountAsync(subscriber => subscriber.IsSubscribed);
        }

        public Task<int> CountAllAsync()
        {
            return _blogDBContext.NewsletterSubscribers.CountAsync();
        }

        private static string Normalize(string email)
        {
            return email.Trim().ToLowerInvariant();
        }
    }
}
