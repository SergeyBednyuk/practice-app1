using DAL.Data;
using DAL.Entities;
using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories;

public class BookRepository(LibraryDbContext context) : IBookRepository
{
    private readonly LibraryDbContext _context = context;
    
    public async Task<IEnumerable<Book>> GetAllAsync()
    {
        return await _context.Books.Include(x => x.Author).ToListAsync();
    }

    public async Task<Book?> GetByIdAsync(Guid id)
    {
        return await _context.Books.Include(x => x.Author).FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<IEnumerable<Book>> GetByAuthorIdAsync(Guid authorId)
    {
        return await _context.Books.Include(x => x.AuthorId).Where(x => x.AuthorId == authorId).ToListAsync();
    }

    public async Task AddAsync(Book entity)
    {
        await _context.Books.AddAsync(entity);
    }

    public void Update(Book entity)
    {
        var bookFromDb = _context.Books.Find(entity.Id);
        if (bookFromDb is not null)
        {
            _context.Entry(bookFromDb).CurrentValues.SetValues(entity);
        }
    }

    public void Delete(Book entity)
    {
        var bookFromDb = _context.Books.Find(entity.Id);
        if (bookFromDb is not null)
        {
            _context.Books.Remove(bookFromDb);
        }
    }
}