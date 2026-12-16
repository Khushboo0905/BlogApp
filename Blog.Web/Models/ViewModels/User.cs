using System.ComponentModel.DataAnnotations;

namespace Blog.Web.Models.ViewModels
{
    public class User
    {
        public Guid Id { get; set; }
        
        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

     
    }
}
