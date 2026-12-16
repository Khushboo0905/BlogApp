// using Azure.Identity;

namespace Blog.Web.Models.ViewModels
{
    public class BlogComment
    {
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Username { get; set; }
    }
}
