namespace Blog.Web.Models.Domain
{
    public class NewsletterSubscriber
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public DateTime SubscriptionDate { get; set; }
        public bool IsSubscribed { get; set; }
        public DateTime? UnsubscribeDate { get; set; }
    }
}
