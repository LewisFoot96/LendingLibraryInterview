using LendingLibraryInterview.Data.Entities;
using LendingLibraryInterview.Data.Infrastructure;

namespace LendingLibraryInterview.Api.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository; 
    public BookService(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }
    public Task AddBookAsync(string title, string author)
    {
        throw new NotImplementedException();
    }

    public Task<List<Book>> SearchBooksByAuthorAsync(string author)
    {
        return _bookRepository.SearchForBookByAuthorAsync(author);
    }

    public Task<List<Book>> SearchBooksByIsbnAsync(string isbn)
    {
        throw new NotImplementedException();
    }

    public Task BorrowBookAsync(int bookId)
    {
        throw new NotImplementedException();
    }

    public Task ReturnBookAsync(int bookId)
    {
        throw new NotImplementedException();
    }
}