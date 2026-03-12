class Director
{
    private string firstName;
    private string lastName;
    private string country;

    public string firstname {get {return firstName;}}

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