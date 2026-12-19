namespace LibraryApi.Models;

public class BookCreateDto{
    public int PageCount {get; set;}
    public string Author {get; set;}
    public string Title {get; set;}
    public string Genre {get; set;}
}