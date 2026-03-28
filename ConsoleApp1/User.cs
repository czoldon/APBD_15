namespace ConsoleApp1;

public abstract class User
{
    private static int _nextId = 1;
    
    public int Id { get; }
    public string Name { get; set; }
    public string Surname { get; set; }
    
    public abstract int MaxActiveRentals { get; }

    protected User(string name, string surname)
    {
        Id = _nextId++;
        Name = name;
        Surname = surname;
    }
}