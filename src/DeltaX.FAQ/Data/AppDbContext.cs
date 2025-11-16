using Microsoft.EntityFrameworkCore;
using DeltaX.FAQ.Models;
using Models = DeltaX.FAQ.Models;

namespace DeltaX.FAQ.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<Models.FAQ> FAQs => Set<Models.FAQ>();
    public DbSet<Models.FAQTag> FAQTags => Set<Models.FAQTag>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configure column names to match database
        modelBuilder.Entity<User>()
            .HasKey(u => u.Id);
        modelBuilder.Entity<User>()
            .Property(u => u.Id).HasColumnName("Id");
        modelBuilder.Entity<User>()
            .Property(u => u.Name).HasColumnName("Name");
        modelBuilder.Entity<User>()
            .Property(u => u.Email).HasColumnName("Email");

        modelBuilder.Entity<Category>()
            .HasKey(c => c.Id);
        modelBuilder.Entity<Category>()
            .Property(c => c.Id).HasColumnName("Id");
        modelBuilder.Entity<Category>()
            .Property(c => c.Name).HasColumnName("Name");

        modelBuilder.Entity<Tag>()
            .HasKey(t => t.Id);
        modelBuilder.Entity<Tag>()
            .Property(t => t.Id).HasColumnName("Id");
        modelBuilder.Entity<Tag>()
            .Property(t => t.Name).HasColumnName("Name");

        modelBuilder.Entity<Models.FAQ>()
            .HasKey(f => f.Id);
        modelBuilder.Entity<Models.FAQ>()
            .Property(f => f.Id).HasColumnName("Id");
        modelBuilder.Entity<Models.FAQ>()
            .Property(f => f.Question).HasColumnName("Question");
        modelBuilder.Entity<Models.FAQ>()
            .Property(f => f.Answer).HasColumnName("Answer");
        modelBuilder.Entity<Models.FAQ>()
            .Property(f => f.CategoryId).HasColumnName("CategoryId");
        modelBuilder.Entity<Models.FAQ>()
            .Property(f => f.CreatedById).HasColumnName("CreatedById");
        modelBuilder.Entity<Models.FAQ>()
            .Property(f => f.UpdatedById).HasColumnName("UpdatedById");

        modelBuilder.Entity<Models.FAQTag>()
            .HasKey(ft => new { ft.FAQId, ft.TagId });
        modelBuilder.Entity<Models.FAQTag>()
            .Property(ft => ft.FAQId).HasColumnName("FAQsId");
        modelBuilder.Entity<Models.FAQTag>()
            .Property(ft => ft.TagId).HasColumnName("TagId");

        modelBuilder.Entity<Models.FAQTag>()
            .HasOne(ft => ft.FAQ)
            .WithMany(f => f.FAQTags)
            .HasForeignKey(ft => ft.FAQId);

        modelBuilder.Entity<Models.FAQTag>()
            .HasOne(ft => ft.Tag)
            .WithMany(t => t.FAQTags)
            .HasForeignKey(ft => ft.TagId);

        modelBuilder.Entity<Models.FAQ>()
            .HasOne(f => f.Category)
            .WithMany(c => c.FAQs)
            .HasForeignKey(f => f.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        base.OnModelCreating(modelBuilder);
    }
}