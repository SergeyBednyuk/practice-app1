using DAL.Entities;

namespace DAL.Interfaces;

public interface IAuthorRepository
{
    Task<IEnumerable<Author>> GetAllAsync();
    Task<Author?> GetByIdAsync(Guid id);
    
    Task AddAsync(Author entity);
    void Update(Author entity);
    void Delete(Author entity);
}