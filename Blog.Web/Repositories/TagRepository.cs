using Blog.Web.Data;
using Blog.Web.Models.Domain;
using Blog.Web.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Blog.Web.Repositories
{
    public class TagRepository : ITagRepository
    {
        private readonly BlogDBContext _blogDBContext;
        public TagRepository(BlogDBContext blogDBContext)
        {
            this._blogDBContext = blogDBContext;
        }

        public async Task<Tag> AddAsync(Tag tag)
        {
            await _blogDBContext.Tags.AddAsync(tag);
            await _blogDBContext.SaveChangesAsync();
            return tag;
        }
        public async Task<Tag?> DeleteAsync(Guid id)
        {
            var tag = await _blogDBContext.Tags.FindAsync(id);
            if (tag != null)
            {
                _blogDBContext.Tags.Remove(tag);
                await _blogDBContext.SaveChangesAsync();
                return tag;
            }
            return null;
        }

        public async Task<IEnumerable<Tag>> GetAllAsync(string? searchQuery = null)
        {
            var query = _blogDBContext.Tags.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                searchQuery = searchQuery.Trim();

                query = query.Where(x =>
                    x.Name.Contains(searchQuery) ||
                    x.DisplayName.Contains(searchQuery));
            }

            return await query.ToListAsync();
        }

        public IQueryable<Tag> GetQueryable(string? searchQuery)
        {
            var query = _blogDBContext.Tags.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                searchQuery = searchQuery.Trim();

                query = query.Where(x =>
                    x.Name.Contains(searchQuery) ||
                    x.DisplayName.Contains(searchQuery));
            }

            return query;
        }
        public async Task<Tag> GetAsync(Guid id)
        {
            return await _blogDBContext.Tags.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Tag?> UpdateAsync(Tag tag)
        {
            var existingTag = await _blogDBContext.Tags.FindAsync(tag.Id);
            if (existingTag != null)
            {
                existingTag.Name = tag.Name;
                existingTag.DisplayName = tag.DisplayName;

                await _blogDBContext.SaveChangesAsync();

                return tag;
            }
            return null;
        }
    }
}
