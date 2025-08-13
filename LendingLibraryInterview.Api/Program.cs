using LendingLibraryInterview.Api.Services;
using LendingLibraryInterview.Data;
using LendingLibraryInterview.Data.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<SQLiteDbContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("SQLiteDbContext"));
});

builder.Services.AddRouting();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IBookRepository, BookRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapGet("api/book", (IBookService bookService, [FromQuery]string authorName) => { bookService.SearchBooksByAuthorAsync(authorName); });
app.Run();
