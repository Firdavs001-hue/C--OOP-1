namespace task4;

public class MovieCatalog
{
    public string CatalogName{get;set;} = string.Empty;

    List<Movie> movies = new List<Movie>();

    public MovieCatalog(){}
    public MovieCatalog(string name)
    {
        CatalogName = name;
    }
    public void AddMovia(Movie movie)
    {
        movies.Add(movie);
    }
    public void RemoveMovie(Movie movie)
    {
        var existing = movies.Find(m=>m.Title == movie.Title);
        if(existing != null)
        {
            movies.Remove(existing);
        }
        else
        {
            Console.WriteLine("We do not have like this movie.");
        }
    }
    public void RemoveMovie(string title)
    {
        var existing = movies.Find(m=>m.Title == title);
        if(existing != null)
        {
            Console.WriteLine($"Title: {existing.Title}, Director: {existing.Title}, Genre: {existing.Genre}");
        }
        else
        {
            Console.WriteLine("We do not have like this movie.");
        }
    }

    public void ShowAllMovie()
    {
        foreach (var existing in movies)
        {
            Console.WriteLine($"--- Title: {existing.Title}, Director: {existing.Title}, Genre: {existing.Genre} ---");
        }
    }

}
