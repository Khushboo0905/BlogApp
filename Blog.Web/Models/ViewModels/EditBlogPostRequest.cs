using Blog.Web.Models.Domain;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Blog.Web.Models.ViewModels
{
    public class EditBlogPostRequest
    {
        public Guid Id { get; set; }
        public string Heading { get; set; } = string.Empty;
        public string? PageTitle { get; set; }
        public string? Content { get; set; }
        public string? Summary { get; set; }
        public string? ShortDescription { get; set; }
        public string? FeaturedImageURL { get; set; }
        public string? URLHandle { get; set; }
        public DateTime PublishedDate { get; set; }
        public string? Author { get; set; }
        public bool Visible { get; set; }
        public PublicationStatus PublicationStatus { get; set; } = PublicationStatus.Draft;
        public DateTime? ScheduledPublishUtc { get; set; }
        public string? Intent { get; set; }
        public IEnumerable<SelectListItem>? Tags { get; set; }
        public string[] SelectedTags { get; set; } = Array.Empty<string>();
    }
}
