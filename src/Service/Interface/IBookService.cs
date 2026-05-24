using BookStoreApi.Models.Dtos;

namespace BookStoreApi.Service.Interface;

public interface IBookService
{
    Task<IEnumerable<BookResponseDto>> GetAllBooksAsync();
    Task<BookResponseDto?> GetBookByIdAsync(int id);
    Task<BookResponseDto> CreateAsync(BookRequestDto bookRequestDto);
    Task<BookResponseDto?> UpdateAsync(int id, BookRequestDto bookResponseDto);
    Task<bool> DeleteAsync(int id);
}

    //HashSet<int> chiaviIdempotenti= new HashSet<int>();

//request oggetto e in header[IdempotencyKey] => x-0002587-Y
// middleware -> guarda la IK e vede se ce l'ha va avanti
//se non ce l'ha la aggiunge e poi prende l'oggetto request e fa quel che deve fare

