using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Data
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<BorrowRecord> BorrowRecords { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Programming", IsActive = true, Description = "Book Related To Software Program" },
                 new Category { Id = 2, Name = "Databases", IsActive = true, Description = "Book About Database Systems" },
                 new Category { Id = 3, Name = "Fiction", IsActive = true, Description = "Fictional Novels and storytelling" }
             );
            modelBuilder.Entity<Book>().HasData(
                new Book { BookId = 1, Title = "Pragmatic Programmer", Author = "Andrew Hunt", ISBN = "999-8989",PublishedDate=new DateTime(1999,10,30), Publisher = "Addison-Wenseley", NumberOfPages = 356, Language = "English", Description = "Classic Practical Book", Quantity = 5, CategoryId = 1, IsActive = true },
                 new Book { BookId = 2, Title = "Clean Code", Author = "Robert Martin", ISBN = "222-3433",PublishedDate=new DateTime(2008,8,1), Publisher = "Prentice Hall", NumberOfPages = 464, Language = "English", Description = "Agile Handbook", Quantity = 15, CategoryId = 1, IsActive = true },
                  new Book { BookId = 3, Title = "Design Pattern", Author = "Erich Gamma", ISBN = "555-5645", PublishedDate=new DateTime(2016,9,20),Publisher = "Addison-Wenseley", NumberOfPages = 395, Language = "English", Description = "Elements Of Reusable object", Quantity = 20, CategoryId = 1, IsActive = true },
                  new Book { BookId = 4, Title = "Sql Internals", Author = "Dmitri horokeva", ISBN = "222-3433",PublishedDate=new DateTime(2016,5,20),Publisher = "Addison-Wenseley", NumberOfPages = 395, Language = "English", Description = "Elements Of Reusable object", Quantity = 20, CategoryId = 1, IsActive = true },
                  new Book { BookId = 5, Title = "Sql Internals", Author = "Dmitri horokeva", ISBN = "222-3433",PublishedDate=new DateTime(2016,5,20),Publisher = "Addison-Wenseley", NumberOfPages = 395, Language = "English", Description = "Elements Of Reusable object", Quantity = 20, CategoryId = 1, IsActive = true },
                  new Book { BookId=6,Title="The Hobbit",Author="J.R.R",ISBN="777-8888",PublishedDate=new DateTime(1937,9,21),Publisher="George Allen & Unwin",NumberOfPages=310,Language="English",Description="Fantasy Novel",Quantity=10,CategoryId=3,IsActive=true },
                  new Book { BookId=7,Title="1984",Author="George Orwell",ISBN="666-7777",PublishedDate=new DateTime(1949,6,8),Publisher="Secker & Warburg",NumberOfPages=328,Language="English",Description="Dystopian Social Science Fiction Novel",Quantity=8,CategoryId=3,IsActive=true },
                  new Book { BookId=8,Title="To Kill a Mockingbird",Author="Harper Lee",ISBN="555-6666",PublishedDate=new DateTime(1960,7,11),Publisher="J.B. Lippincott & Co.",NumberOfPages=281,Language="English",Description="Classic of Modern American Literature",Quantity=12,CategoryId=3,IsActive=true },
                  new Book { BookId=9,Title="Head First Design Pattern",Author="Eric FreeMan",ISBN="444-5555",PublishedDate=new DateTime(2004,10,25),Publisher="O'Reilly Media",NumberOfPages=694,Language="English",Description="Brain-Friendly Guide",Quantity=7,CategoryId=1,IsActive=true },
                  new Book { BookId=10,Title="Refactoring",Author="Martin Fowler",ISBN="333-4444",PublishedDate=new DateTime(1999,7,8),Publisher="Addison-Wesley",NumberOfPages=431,Language="English",Description="Improving the Design of Existing Code",Quantity=9,CategoryId=1,IsActive=true }
            );
            //modelBuilder.Entity<User>().HasData(
            //    new User { UserId = 1, FullName = "Alice Johnson", Email = "Alice@Gmail.com", Phone = "123456789", IsActive = true },
            //    new User { UserId = 2, FullName = "Bob Smith", Email = "Bob@Gmail.com", Phone = "987654321", IsActive = true },
            //    new User { UserId = 3, FullName = "Charlie Brown", Email = "Charlie@Gmail.com", Phone = "555666777", IsActive = true },
            //    new User { UserId = 4, FullName = "David Wilson", Email = "David@Gamil.Com", Phone = "444555666", IsActive = true },
            //    new User { UserId = 5, FullName = "Eva Green", Email = "Eva@Gmail.com", Phone = "111222333", IsActive = true });

        }
    }
}
