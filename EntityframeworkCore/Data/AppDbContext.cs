using EntityframeworkCore.Models;
using Microsoft.EntityFrameworkCore;

namespace EntityframeworkCore.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        // Represents the Books table and allows queries and changes to book records.
        public DbSet<Book> Books => Set<Book>();
    }

   
}
