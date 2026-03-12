class Movie
{
    private string title;
    private int duration;
    private Director director;
    private Studio studio;
    public void Display()
    {
        Console.WriteLine($"Titre : {title}, Durée : {duration}, Directeur : {director.firstname}");
    }

    public Movie(string title, int duration, Director director, Studio studio)
    {
        this.title = title;
        this.duration = duration;
        this.director = director;
        this.studio = studio;
    }

    public string getTitle()
    {
        return title;
    }

    public int getDuration()
    {
        return duration;
    }

    public Studio getStudio()
    {
        return studio;
    }
}