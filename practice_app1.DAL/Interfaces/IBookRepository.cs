using DAL.Entities;

namespace DAL.Interfaces;

public interface IBookRepository
{
    Task<IEnumerable<Book>> GetAllAsync();
    Task<Book?> GetByIdAsync(Guid id);

    Task<IEnumerable<Book>> GetByAuthorIdAsync(Guid authorId);
    
    Task AddAsync(Book entity);
    void Update(Book entity);
    void Delete(Book entity);
}