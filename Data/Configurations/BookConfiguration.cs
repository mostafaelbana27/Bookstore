using Bookstore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bookstore.Data.Configurations;

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Title).IsRequired().HasMaxLength(300);
        builder.Property(b => b.ISBN).IsRequired().HasMaxLength(20);
        builder.HasIndex(b => b.ISBN).IsUnique();
        builder.Property(b => b.Price).HasColumnType("decimal(18,2)");
        builder.Property(b => b.Language).HasMaxLength(50);

        // Soft delete query filter
        builder.HasQueryFilter(b => !b.IsDeleted);

        // Concurrency token
        builder.Property(b => b.RowVersion).IsRowVersion();

        // Many-to-Many: Book <-> Author
        builder.HasMany(b => b.Authors)
               .WithMany(a => a.Books)
               .UsingEntity("BookAuthors");

        // Many-to-Many: Book <-> Category
        builder.HasMany(b => b.Categories)
               .WithMany(c => c.Books)
               .UsingEntity("BookCategories");

        // One-to-Many: Publisher -> Books
        builder.HasOne(b => b.Publisher)
               .WithMany(p => p.Books)
               .HasForeignKey(b => b.PublisherId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
