class Playlist
{
    private string name;
    private List<Movie> movies;
    public void addMovie(Movie movie)
    {
        if (movies == null)
        {
            List<Movie> movies = new List<Movie>();
            movies.Add(movie);
            this.movies = movies;
        } else
        {
            movies.Add(movie);
        }
    }

    public void displayMovies()
    {
        foreach(Movie mov in movies)
        {
            Console.WriteLine($"- {mov.getTitle()} ({mov.getDuration()} min), studio : {mov.getStudio().getName()}");
        }
    }

    public Playlist(string name)
    {
        this.name = name;   
    }
}