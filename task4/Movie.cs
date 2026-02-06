namespace task4;

public class Movie
{
    public string Title{get;set;} = string.Empty;
    public string Director{get;set;} = string.Empty;
    public int ReleaseYear{get;set;}
    public string Genre{get;set;} = string.Empty;

    public Movie(){}
    public Movie(string title, string director, int year, string genre)
    {
        Title = title;
        Director = director;
        ReleaseYear = year;
        Genre = genre;
    }
}
