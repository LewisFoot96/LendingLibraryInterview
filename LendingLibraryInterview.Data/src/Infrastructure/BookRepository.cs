using LendingLibraryInterview.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace LendingLibraryInterview.Data.Infrastructure;

public class BookRepository : IBookRepository
{
    private readonly SQLiteDbContext _sqLiteDbContext; 
    
    public BookRepository(SQLiteDbContext sqLiteDbContext)
    {
        _sqLiteDbContext = sqLiteDbContext;
    }
    public async Task<List<Book>> SearchForBookByAuthorAsync(string author)
    {
        return await _sqLiteDbContext.Books.Where(x => x.Author == author).ToListAsync();
    }
}