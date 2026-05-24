using BookStoreApi.Context;
using BookStoreApi.Models;
using BookStoreApi.Models.Dtos;
using BookStoreApi.Service.Interface;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApi.Service;

public class BookService : IBookService
{
    //iniettare il contenitore DI
    private readonly BookStoreContext _context;


    public BookService(BookStoreContext context)
    {
        _context = context;
    }
    public async Task<IEnumerable<BookResponseDto>> GetAllBooksAsync()
    {
       return await _context.Books
            .AsNoTracking()
            .Select(book =>
             MapResponseDto(book))
            .ToListAsync();
    }

    public async Task<BookResponseDto?> GetBookByIdAsync(int id)
    {
        Book? book = await _context.Books
            .AsNoTracking()
            .FirstOrDefaultAsync(book => book.Id == id);

        if (book is null) { 
            return null;
        }

        return MapResponseDto(book);
    }

    public async Task<BookResponseDto> CreateAsync(BookRequestDto request)
    {
        var book = MapBook(request);


        _context.Books.Add(book); // Aggiunge al change Tracker (stato:Added)
        await _context.SaveChangesAsync(); // GENERA INSERT

        return MapResponseDto(book);
    }

    public async Task<BookResponseDto?> UpdateAsync(int id, BookRequestDto bookResponseDto)
    {
        Book? book = await _context.Books.FindAsync(id);

        if (book is null)
        {
            return null;
        }

        book.Title = bookResponseDto.Title;
        book.Description = bookResponseDto.Description;
        book.Author = bookResponseDto.Author;
        book.Isbn = bookResponseDto.Isbn;
        book.Price = bookResponseDto.Price;


             _context.Update(book);

        await _context.SaveChangesAsync(); // GENERA UPDATE SET ... WHERE Id=@id

        return MapResponseDto(book);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var book = await _context.Books.FindAsync(id);

        if(book == null)
        {
            return false;
        }
        //_context.Books.Remove(book); Stato: Deleted nel Change Tracker, ma a noi non serve
                                        // Perchè facciamo la soft delete.

        book.IsDeleted = true;

        return await _context.SaveChangesAsync() == 1;
    }

    private static BookResponseDto MapResponseDto(Book book)
    {
        return new BookResponseDto
        {
            Author = book.Author,
            Title = book.Title,
            CreatedAt = book.CreatedAt,
            Desription = book.Description,
            Isbn = book.Isbn,
            Price = book.Price,
        };
    }

    private static Book MapBook(BookRequestDto dto)
    {
        return new Book
        {
            Author = dto.Author,
            Title = dto.Title,
            Isbn = dto.Isbn,
            Price =dto.Price ,
            Description= dto.Description
        };
    }




}
