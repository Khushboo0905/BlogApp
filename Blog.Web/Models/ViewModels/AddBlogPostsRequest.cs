using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Blog.Web.Models.ViewModels
{
    public class AddBlogPostsRequest
    {
        [Required]
        public string Heading { get; set; }
        [Required]
        public string PageTitle { get; set; }
        [Required]
        public string Content { get; set; }
        public string? Summary { get; set; }
        [Required]
        public string ShortDescription { get; set; }
        [Required]
        public string FeaturedImageURL { get; set; }
        public string? URLHandle { get; set; }
        [Required]
        public DateTime PublishedDate { get; set; }
        [Required]
        public string Author { get; set; }
        public bool Visible { get; set; }
        //Display tag
        public IEnumerable<SelectListItem>? Tags { get; set; }
        //Collect tag
        
        public string[] SelectedTags { get; set; } = Array.Empty<string>();
    }
}
