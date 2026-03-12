class Director
{
    private string firstName;
    private string lastName;
    private string country;

    public void Display()
    {
        Console.WriteLine($"Prénom : {firstName}, Nom : {lastName}, Pays : {country}");
    }

    public Director(string firstName, string lastName, string country)
    {
        this.firstName = firstName;
        this.lastName = lastName;
        this.country = country;
    }
}