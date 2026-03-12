namespace uml_cinema_training;

class Program
{
    static void Main(string[] args)
    {
        Movie m1 = new Movie("PEDRAK", 155);
        m1.Display();

        Director d1 = new Director("Pedrak", "sevrette", "FRANCE");
        d1.Display();
    }
}
