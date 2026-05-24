using System.ComponentModel.DataAnnotations;

namespace BookStoreApi.Models;

public class Book
{
    // EF riconosce automaticamente "Id" come chiave primaria (convention)
    public int Id { get; set; }

    //required = NOT NULL a DB
    public required string Title { get; set; }
    public required string Author { get; set; }
    public required decimal Price { get; set; }
    public bool IsDeleted { get; set; }
    public string Description { get; set; }
    //Nullable
    public string? Isbn { get; set; }
    

    //proprietà di default

    public DateTime CreatedAt {  get; set; }= DateTime.Now;

}
