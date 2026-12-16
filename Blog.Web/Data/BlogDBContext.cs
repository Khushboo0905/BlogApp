using Blog.Web.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace Blog.Web.Data
{
    public class BlogDBContext : DbContext
    {
        public BlogDBContext(DbContextOptions<BlogDBContext> dbContextOptions):base(dbContextOptions) { }
        public DbSet<BlogPost> BlogPosts  { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<BlogPostLike> BlogPostLikes { get; set; }
        public DbSet<BlogPostComment> BlogPostComments { get; set; }
        public DbSet<NewsletterSubscriber> NewsletterSubscribers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BlogPost>(entity =>
            {
                entity.Property(blogPost => blogPost.PublicationStatus)
                    .HasConversion<int>()
                    .IsRequired();
                entity.Property(blogPost => blogPost.ViewCount)
                    .HasDefaultValue(0);
                entity.Property(blogPost => blogPost.AuthorUserId)
                    .HasMaxLength(450);
                entity.HasIndex(blogPost => new { blogPost.PublicationStatus, blogPost.ScheduledPublishUtc });
            });

            modelBuilder.Entity<NewsletterSubscriber>(entity =>
            {
                entity.Property(subscriber => subscriber.Email)
                    .HasMaxLength(256)
                    .IsRequired();
                entity.HasIndex(subscriber => subscriber.Email)
                    .IsUnique();
            });
        }
    }
}
