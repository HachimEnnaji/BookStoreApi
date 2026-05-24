using BookStoreApi.Models.Dtos;
using BookStoreApi.Service;
using BookStoreApi.Service.Interface;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookController : ControllerBase
{
    private readonly IBookService _service;

    public BookController(IBookService service)
    {
        _service = service;
    }


    [HttpGet]
    public async Task<IActionResult> GetAll()
    {

        var books = await _service.GetAllBooksAsync();

        return Ok(books); // 200 + json array
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetBookById(int id)
    {

        BookResponseDto? book = await _service.GetBookByIdAsync(id);

        if(book is null)
        {
            return NotFound(new { message = $"Libro con Id {id} non trovato" });
        }


        return Ok(book); // 200 + json array
    }

    [HttpPost]
    [ProducesResponseType(typeof(BookResponseDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] BookRequestDto dto)
    {

        var created = await _service.CreateAsync(dto);

        return Ok(created);
    }


    // PUT api/books/5
    // Aggiorna un libro esistente (sostituzione completa)

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(BookResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] BookRequestDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);

        if (updated is null)
            return NotFound(new { message = $"Libro con Id {id} non trovato" });

        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {

        bool isDeleted = await _service.DeleteAsync(id);

        if (!isDeleted)
        {
            return NotFound(new { message = $"Libro con id {id} non trovato" });
        }

        return NoContent();
    }
}
