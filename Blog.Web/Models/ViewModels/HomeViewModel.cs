using Blog.Web.Helpers;
using Blog.Web.Models.Domain;

namespace Blog.Web.Models.ViewModels
{
    public class HomeViewModel
    {
        public PaginatedList<BlogPost>? BlogPosts { get; set; }
        public BlogPost? Featured { get; set; }
        public IEnumerable<Tag> Tags { get; set; } = Array.Empty<Tag>();
        public IEnumerable<string> Authors { get; set; } = Array.Empty<string>();
        public BlogPostSearchRequest Filters { get; set; } = new();
    }
}
