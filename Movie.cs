class Movie
{
    private string title;
    private int duration;
    private Director director;
    public void Display()
    {
        Console.WriteLine($"Titre : {title}, Durée : {duration}, Directeur : {director.firstname}");
    }

    public Movie(string title, int duration, Director director)
    {
        this.title = title;
        this.duration = duration;
        this.director = director;
    }
}