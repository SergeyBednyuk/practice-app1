using Microsoft.EntityFrameworkCore;
using practice_app1.DAL.Entities;

namespace practice_app1.Domain.Data;

public class LibraryDbContext : DbContext
{
    public DbSet<Book> Books { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}