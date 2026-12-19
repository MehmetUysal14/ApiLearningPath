namespace LibraryApi.Models;

public class Book{
    public int Id {get; init;}
    public string? Title {get; init;}
    public string? Author {get; init;}
    public int PageCount {get; init;}
    public string? Genre {get; init;}
    public bool IsAvailable {get; init;}
}