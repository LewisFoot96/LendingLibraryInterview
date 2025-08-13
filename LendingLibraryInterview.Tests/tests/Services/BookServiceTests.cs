using LendingLibraryInterview.Api.Services;
using LendingLibraryInterview.Data.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace LendingLibraryInterview.Tests.tests.Services;

public class BookServiceTests : InMemoryDatabaseTestsBase
{
    
    [Fact]
    public async Task SearchBooksByAuthorAsync_AuthorIsPresent_ReturnsListOfBooks()
    {
        //Arrange 
        var dbContext = BuildContext();
        IBookRepository repository = new BookRepository(dbContext);
        var sut = new BookService(repository);
        
        //Act
        const string author = "Harper Lee";
        var result = await sut.SearchBooksByAuthorAsync(author);

        //Assert
        Assert.Equal(2, result.Count);
        Assert.All(result, x => Assert.Equal(author, x.Author));
    }
}