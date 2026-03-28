namespace ConsoleApp1;

public abstract class Equipment
{
    private static int _nextId = 1;

    public int Id { get; }
    public string Name { get; set; }
    public EquipmentStatus Status { get; set; }

    protected Equipment(int id, string name, EquipmentStatus status)
    {
        Id = _nextId++;
        Name = name;
        Status = status;
    }
    
}
    
