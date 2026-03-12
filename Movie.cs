class Movie
{
    private string title;
    private int duration;
    public void Display()
    {
        Console.WriteLine($"Titre : {title}, Durée : {duration}");
    }

    public Movie(string title, int duration)
    {
        this.title = title;
        this.duration = duration;
    }
}