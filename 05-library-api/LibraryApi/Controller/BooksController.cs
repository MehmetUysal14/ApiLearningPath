namespace LibraryApi.Controllers;

using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/books")]
public class BooksController : ControllerBase{
    private static readonly List<Book> books = new List<Book>{
        new Book{
            Id = 1,
            Title = "Suç ve Ceza",
            Author = "Fyodor Dostoyevski",
            PageCount = 687,
            Genre = "Classic",
            IsAvailable = false
        },
        new Book{
            Id = 2,
            Title = "Dune",
            Author = "Frank Herbert",
            PageCount = 712,
            Genre = "Sci-Fi",
            IsAvailable = false
        },
        new Book{
            Id = 3,
            Title = "Saatleri Ayarlama Enstitüsü",
            Author = "Ahmet Hamdi Tanpınar",
            PageCount = 382,
            Genre = "Novel",
            IsAvailable = false
        }
    };

    [HttpGet]
    public IActionResult GetBooks(){
        List<BookSummaryDto> bookSummaryDtos = new List<BookSummaryDto>();


        foreach(Book book in books){
            BookSummaryDto bookSummaryDto = new BookSummaryDto();
            bookSummaryDto.Id = book.Id;
            bookSummaryDto.Author = book.Author;
            bookSummaryDto.Title = book.Title;

            bookSummaryDtos.Add(bookSummaryDto);
        }

        if(bookSummaryDtos.Count == 0)
            return NotFound("Book not found!");

        return Ok(bookSummaryDtos);
    }

    [HttpGet("{Id:int}")]
    public IActionResult SearchById(int Id){
        Book foundBook = null;
        
        foreach(Book book in books){
            if(book.Id == Id){
                foundBook = book;
                break;
            }
        }
        
        if(foundBook == null)
            return NotFound("Book not found!");

        return Ok(foundBook);
    }

    [HttpGet("search")]
    public IActionResult SearchByGenre(string Genre){
        List<BookSummaryDto> sameGenreBooks = new List<BookSummaryDto>();

        foreach(Book book in books){
            BookSummaryDto bookSummaryDto = new BookSummaryDto();
            if(book.Genre.ToLower() == Genre.ToLower() ){
                bookSummaryDto = new BookSummaryDto{
                    Id = book.Id,
                    Author = book.Author,
                    Title = book.Title
                };
                sameGenreBooks.Add(bookSummaryDto);
            }
        }

        if(sameGenreBooks.Count == 0)
            return NotFound("Book not found!");

        return Ok(sameGenreBooks);
    }

    [HttpPost]
    public IActionResult CreateBook(BookCreateDto createDto){
        Book addedBook = new Book();

        if(string.IsNullOrWhiteSpace(createDto.Title) || createDto.PageCount <= 0)
            return BadRequest("Geçersiz kitap bilgisi!");
        
        addedBook = new Book{
            Id = books[books.Count-1].Id + 1,
            PageCount = createDto.PageCount,
            Author = createDto.Author,
            Title = createDto.Title,
            Genre = createDto.Genre,
            IsAvailable = true
        };

        if(addedBook != null)
            books.Add(addedBook);

        return Created("", addedBook);
    }
}
