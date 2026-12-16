using System.ComponentModel.DataAnnotations;

namespace Blog.Web.Models.ViewModels
{
    public class NewsletterSubscribeRequest
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [MaxLength(256)]
        public string Email { get; set; } = string.Empty;
    }
}
