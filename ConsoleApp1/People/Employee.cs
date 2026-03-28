namespace ConsoleApp1.People;

public class Employee : User
{
    public string Department { get; set; }
    public override int MaxActiveRentals => 5;
    
    public Employee(string name, string surname, string department)  : base(name, surname)
    {
        Department = department;
    }
}