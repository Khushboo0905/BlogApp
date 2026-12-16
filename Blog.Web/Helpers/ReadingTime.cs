using System.Text.RegularExpressions;

namespace Blog.Web.Helpers
{
    public static class ReadingTime
    {
        public static int EstimateMinutes(string? html)
        {
            if (string.IsNullOrWhiteSpace(html))
            {
                return 1;
            }

            var text = Regex.Replace(html, "<[^>]+>", " ");
            var words = Regex.Matches(text, @"\S+").Count;
            return Math.Max(1, (int)Math.Ceiling(words / 200d));
        }
    }
}
