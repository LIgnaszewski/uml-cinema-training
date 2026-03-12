namespace uml_cinema_training;

class Program
{
    static void Main(string[] args)
    {
        Director d1 = new Director("Pedrak", "sevrette", "FRANCE");
        d1.Display();

        Movie m1 = new Movie("PEDRAK", 155, d1);
        m1.Display();
    }
}
