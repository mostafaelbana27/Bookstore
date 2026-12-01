using Bookstore.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Data;

public static class DataSeeder
{
    private static readonly string[] Roles = ["Guest", "Customer", "Staff", "Admin"];

    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var context = services.GetRequiredService<AppDbContext>();

        // 1. Create roles
        foreach (var role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // 2. Create default Admin account
        const string adminEmail = "admin@bookstore.com";
        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                FirstName = "Super",
                LastName  = "Admin",
                Email     = adminEmail,
                UserName  = adminEmail,
                IsActive  = true,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(admin, "Admin@123456");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, "Admin");
        }

        // 3. Create default Staff account
        const string staffEmail = "staff@bookstore.com";
        var staff = await userManager.FindByEmailAsync(staffEmail);
        if (staff is null)
        {
            staff = new ApplicationUser
            {
                FirstName = "Store",
                LastName  = "Manager",
                Email     = staffEmail,
                UserName  = staffEmail,
                IsActive  = true,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(staff, "Staff@123456");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(staff, "Staff");
        }

        // 4. Create default Customer account
        const string customerEmail = "customer@bookstore.com";
        var customer = await userManager.FindByEmailAsync(customerEmail);
        if (customer is null)
        {
            customer = new ApplicationUser
            {
                FirstName = "John",
                LastName  = "Doe",
                Email     = customerEmail,
                UserName  = customerEmail,
                IsActive  = true,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(customer, "Customer@123456");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(customer, "Customer");
        }

        // 5. Seed Catalog (Publisher, Author, Category, Book)
        if (!await context.Publishers.AnyAsync())
        {
            var publisher = new Publisher
            {
                Name = "O'Reilly Media",
                Website = "https://www.oreilly.com"
            };
            context.Publishers.Add(publisher);

            var author1 = new Author { Name = "Robert C. Martin", Bio = "Known as Uncle Bob, software engineer and author." };
            var author2 = new Author { Name = "Martin Fowler", Bio = "Software developer, author and speaker on enterprise software design." };
            context.Authors.AddRange(author1, author2);

            var catSoftware = new Category { Name = "Software Engineering", Description = "Architecture, Clean Code and Best Practices" };
            var catCSharp = new Category { Name = ".NET & C#", Description = "Programming with Microsoft .NET and C#" };
            context.Categories.AddRange(catSoftware, catCSharp);

            await context.SaveChangesAsync();

            var book1 = new Book
            {
                Title = "Clean Code: A Handbook of Agile Software Craftsmanship",
                ISBN = "9780132350884",
                Description = "Even bad code can function. But if code isn't clean, it can bring a development organization to its knees.",
                Price = 39.99m,
                PublicationDate = new DateTime(2008, 8, 1),
                Language = "English",
                PageCount = 464,
                StockQuantity = 25,
                PublisherId = publisher.Id,
                Authors = [author1],
                Categories = [catSoftware]
            };

            var book2 = new Book
            {
                Title = "Refactoring: Improving the Design of Existing Code",
                ISBN = "9780201485677",
                Description = "A guide to refactoring patterns and best practices.",
                Price = 44.99m,
                PublicationDate = new DateTime(2018, 11, 20),
                Language = "English",
                PageCount = 448,
                StockQuantity = 15,
                PublisherId = publisher.Id,
                Authors = [author2],
                Categories = [catSoftware, catCSharp]
            };

            context.Books.AddRange(book1, book2);
            await context.SaveChangesAsync();
        }
    }
}
