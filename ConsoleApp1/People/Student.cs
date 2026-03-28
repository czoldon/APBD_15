namespace ConsoleApp1.People;

public class Student : User
{
    public string StudentNumber { get; set; }
    public override int MaxActiveRentals => 2;

    public Student(string name, string surname, string studentNumber) 
        : base(name, surname)
    {
        StudentNumber = studentNumber;
    }
}