using Blog.Web.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Blog.Web.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AuthDBContext _authDBContext;
        public UserRepository(AuthDBContext authDBContext) 
        { 
        this._authDBContext = authDBContext;
        }
        public async Task<IEnumerable<IdentityUser>> GetAll(string? searchQuery = null)
        {
            var query = _authDBContext.Users.AsQueryable();

            // Exclude Super Admin
            query = query.Where(x => x.Email != "superadmin@bloggie.com");

            // Filtering
            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                query = query.Where(x =>
                    x.Email.Contains(searchQuery) ||
                    x.UserName.Contains(searchQuery));
            }

            return await query.ToListAsync();
        }


    }
}
