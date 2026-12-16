using Blog.Web.Models.Domain;

namespace Blog.Web.Models.ViewModels
{
    public class BlogDashboardStats
    {
        public int TotalPosts { get; set; }
        public int Published { get; set; }
        public int Drafts { get; set; }
        public int Scheduled { get; set; }
        public int TotalViews { get; set; }
        public int SubscriberCount { get; set; }
        public int ActiveSubscribers { get; set; }
        public IReadOnlyList<BlogPost> RecentPosts { get; set; } = Array.Empty<BlogPost>();
    }
}
