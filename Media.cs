class Media
{
    private string title;
    private int duration;

    public string Title
    {
        get {return title;}
        set {title = value;}
    }
    public int Duration
    {
        get {return Duration;}
        set {duration = value;}
    }

    public void setMedia(string title, int duration)
    {
        this.title = title;
        this.duration = duration;
    }
}