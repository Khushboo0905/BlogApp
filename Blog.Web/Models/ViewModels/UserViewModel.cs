using System.ComponentModel.DataAnnotations;

namespace Blog.Web.Models.ViewModels
{
    public class UserViewModel
    {
        public List<User> Users { get; set; } = new();
        public Guid Id { get; set; }
        [Required(ErrorMessage = "Username is required.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
        public bool AdminRoleCheckBox { get; set; }
    }
}
