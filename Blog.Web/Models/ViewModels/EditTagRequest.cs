using System.ComponentModel.DataAnnotations;

namespace Blog.Web.Models.ViewModels
{
    public class EditTagRequest
    {
        public Guid Id { get; set; }
        [Required]
        public required string Name { get; set; }
        [Required]
        public required string DisplayName { get; set; }
    }
}
