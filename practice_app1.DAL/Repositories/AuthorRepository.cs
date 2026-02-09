using DAL.Data;
using DAL.Entities;
using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories;

public class AuthorRepository(LibraryDbContext context) : IAuthorRepository
{
    private readonly LibraryDbContext _context = context;

    public async Task<IEnumerable<Author>> GetAllAsync()
    {
        return await _context.Authors.ToListAsync();
    }

    public async Task<Author?> GetByIdAsync(Guid id)
    {
        return await _context.Authors.FindAsync(id);
    }

    public async Task AddAsync(Author entity)
    {
        // entity.Id = Guid.NewGuid();
        await _context.Authors.AddAsync(entity);
    }

    public void Update(Author entity)
    {
        var authorFromDb = _context.Authors.Find(entity.Id);
        if (authorFromDb is not null)
        {
            _context.Entry(authorFromDb).CurrentValues.SetValues(entity);
        }
    }

    public void Delete(Author entity)
    {
        var authorFromDb = _context.Authors.Find(entity.Id);
        if (authorFromDb is not null)
        {
            _context.Authors.Remove(authorFromDb);
        }
    }
}