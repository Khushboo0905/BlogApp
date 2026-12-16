using System.Text.RegularExpressions;

namespace Blog.Web.Helpers
{
    public static class SlugHelper
    {
        public static string Slugify(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return Guid.NewGuid().ToString("n")[..8];
            }

            var slug = value.Trim().ToLowerInvariant();
            slug = Regex.Replace(slug, @"[^a-z0-9\s-]", "");
            slug = Regex.Replace(slug, @"\s+", "-");
            slug = Regex.Replace(slug, "-{2,}", "-").Trim('-');
            return string.IsNullOrEmpty(slug) ? Guid.NewGuid().ToString("n")[..8] : slug;
        }
    }
}
