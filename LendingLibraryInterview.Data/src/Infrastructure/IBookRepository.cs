using LendingLibraryInterview.Data.Entities;

namespace LendingLibraryInterview.Data.Infrastructure;

public interface IBookRepository
{
    public Task<List<Book>> SearchForBookByAuthorAsync(string author);
}