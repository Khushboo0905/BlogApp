using Blog.Web.Helpers;
using Blog.Web.Models.Domain;
using Blog.Web.Models.ViewModels;

namespace Blog.Web.Repositories
{
    public interface INewsletterRepository
    {
        Task<SubscriptionResult> SubscribeAsync(string email);

        Task<SubscriptionResult> UnsubscribeAsync(string email);

        Task<PaginatedList<NewsletterSubscriber>> ListAsync(int page, int pageSize);

        Task<IReadOnlyList<NewsletterSubscriber>> GetAllAsync();

        Task<int> CountActiveAsync();

        Task<int> CountAllAsync();
    }
}
