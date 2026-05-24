using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace BookStoreApi.Models.Dtos;

/// <summary>
///  DTOS/ - Data Transfer Objects
///  
/// I DTO sono "forme di dati" pensate per il trasporto HTTP.  --> Hiding
/// Non sono entità del DB: non hanno id, field ecc...
/// 
/// Perchè Usarli?
/// 
/// - Non esponiamo mai direttamente il model al client
/// - possiamo validare gli input in modo separato dall'entità
/// 
/// client -> server
///        <- 
/// </summary>


// Usato nel POST /books e PUT /books/{id}
public class BookRequestDto
{
    [Required(ErrorMessage ="Il titolo è obbligatorio")]
    [MaxLength(200)]
    public required string Title { get; set; }

    [Required(ErrorMessage = "L' autore è obbligatorio")]
    [MaxLength(200)]
    public required string Author { get; set; }
    public string? Isbn { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 9999.99,ErrorMessage ="Il prezzo deve essere tra 0.01 e 9999.99")]
    public decimal Price { get; set; }
}


// DTO in Uscita 

// per quali method verb lo usiamo? GET, POST, PUT

public class BookResponseDto
{

    public required string Title { get; set; }
    public required string Author { get; set; }
    public string Desription { get; set; } = string.Empty;
    public string? Isbn { get; set; }
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; }
}