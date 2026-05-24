using BookStoreApi.Context;
using BookStoreApi.Service;
using BookStoreApi.Service.Interface;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApi;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddControllers();
        builder.Services.AddScoped<IBookService, BookService>();
        builder.Services.AddDbContext<BookStoreContext>(
            options => options.UseSqlServer(
                builder.Configuration.GetConnectionString("DefaultConnection")));

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        builder.Services.AddOpenApi();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapSwagger();
        }
        app.UseSwagger();
        app.UseSwaggerUI();
        app.UseHttpsRedirection();

        app.UseAuthorization();
        


        app.MapControllers();

        app.Run();
    }
}
