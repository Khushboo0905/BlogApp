namespace Blog.Web.Models.Domain
{
    public class BlogPost
    {
        public Guid Id { get; set; }
        public  string Heading { get; set; }
        public  string PageTitle { get; set; }
        public  string Content {  get; set; }
        public string? Summary { get; set; }
        public  string ShortDescription { get; set; }
        public  string FeaturedImageURL { get; set; }
        public  string URLHandle { get; set; }
        public  DateTime PublishedDate { get; set; }
        public  string Author {  get; set; }
        public  bool Visible { get; set; }
        public PublicationStatus PublicationStatus { get; set; } = PublicationStatus.Published;
        public DateTime? ScheduledPublishUtc { get; set; }
        public string? AuthorUserId { get; set; }
        public int ViewCount { get; set; }
        public ICollection<Tag>? Tags { get; set; }
        public ICollection<BlogPostComment> Comments { get; set; } = new List<BlogPostComment>();
        public ICollection<BlogPostLike> Likes { get; set; } = new List<BlogPostLike>();
    }
}
