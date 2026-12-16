using Microsoft.EntityFrameworkCore;
using Blog.Web.Data;
using Blog.Web.Models.Domain;

namespace Blog.Web.Repositories
{
    public class BlogPostLikeRepository : IBlogPostLikeRepository
    {
        private readonly BlogDBContext blogDBContext;

        public BlogPostLikeRepository(BlogDBContext blogDBContext)
        {
            this.blogDBContext = blogDBContext;
        }

        public async Task<BlogPostLike> AddLikeForBlog(BlogPostLike blogPostLike)
        {
            await blogDBContext.BlogPostLikes.AddAsync(blogPostLike);
            await blogDBContext.SaveChangesAsync();
            return blogPostLike;
        }

        public async Task<IEnumerable<BlogPostLike>> GetLikesForBlog(Guid blogPostId)
        {
            return await blogDBContext.BlogPostLikes.Where(x => x.BlogPostId == blogPostId).ToListAsync();
        }

        public async Task<int> GetTotalLikes(Guid blogPostId)
        {
            return await blogDBContext.BlogPostLikes.CountAsync(x => x.BlogPostId == blogPostId);
        }
    }
}
