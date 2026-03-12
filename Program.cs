namespace uml_cinema_training;

class Program
{
    static void Main(string[] args)
    {
        Director d1 = new Director("Pedrak", "sevrette", "FRANCE");
        d1.Display();

        Studio s1 = new Studio("bzqd", "AMIENS");

        Movie m1 = new Movie("PEDRAK", 155, d1, s1);
        Movie m2 = new Movie("SEVRETTE", 200, d1, s1);

        Playlist p1 = new Playlist("DAST");
        p1.addMovie(m1);
        p1.addMovie(m2);
        p1.displayMovies();
    }
}
