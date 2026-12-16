
using System.Security.Claims;
using Blog.Web.Models.Domain;

namespace Blog.Web.Helpers
{
    public static class BlogPostAccess
    {
        public static bool CanManageAll(ClaimsPrincipal user)
        {
            return user.IsInRole("SuperAdmin");
        }

        public static bool CanManage(ClaimsPrincipal user, BlogPost post)
        {
            if (CanManageAll(user))
            {
                return true;
            }

            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

            return user.IsInRole("Admin")
                && !string.IsNullOrEmpty(userId)
                && string.Equals(
                    post.AuthorUserId,
                    userId,
                    StringComparison.Ordinal);
        }

        public static bool IsPublic(BlogPost post)
        {
            return post.PublicationStatus == PublicationStatus.Published
                && post.Visible;
        }
    }
}
