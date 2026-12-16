using Blog.Web.Models.Domain;

namespace Blog.Web.Models.ViewModels
{
    public class BlogPostSearchRequest
    {
        public const int DefaultPageSize = 8;
        public const int MaxPageSize = 24;

        public string? Search { get; set; }
        public string? Author { get; set; }
        public List<Guid> CategoryIds { get; set; } = new();
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string Sort { get; set; } = "latest";
        public PublicationStatus? Status { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = DefaultPageSize;
        public bool PublicOnly { get; set; }
        public string? OwnerUserId { get; set; }

        public void Normalize()
        {
            if (Page < 1)
            {
                Page = 1;
            }

            if (PageSize < 1)
            {
                PageSize = DefaultPageSize;
            }

            if (PageSize > MaxPageSize)
            {
                PageSize = MaxPageSize;
            }

            Sort = Sort?.Trim().ToLowerInvariant() switch
            {
                "oldest" => "oldest",
                "popular" => "popular",
                _ => "latest"
            };

            Search = string.IsNullOrWhiteSpace(Search) ? null : Search.Trim();
            Author = string.IsNullOrWhiteSpace(Author) ? null : Author.Trim();
            CategoryIds = CategoryIds.Where(id => id != Guid.Empty).Distinct().ToList();
        }
    }
}
