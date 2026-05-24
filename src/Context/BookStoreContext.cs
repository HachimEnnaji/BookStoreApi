using BookStoreApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApi.Context;

public class BookStoreContext: DbContext
{
    //Il costruttore riceve DBContextOptions tramite DI

    //(La connection string che sarà configurata nel program.cs)
    public BookStoreContext(DbContextOptions<BookStoreContext> options)
        :base(options){}


    //DbSet<T> = rappresentazione della tabella "Books" nel DB

    //Tramite questo accediamo a tutti i libri con LINQ
   public DbSet<Book> Books { get; set; }


    // OnModelCreating permette di configurare il mapping
    //in modo esplicito ed è un alternativa agli attributi
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}
