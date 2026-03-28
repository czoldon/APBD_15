namespace ConsoleApp1.Items;

public class Projector : Equipment
{
    public string Resolution { get; set; }
    public int Brightness { get; set; }

    public Projector(string name, string resolution, int brightness)
        : base(name)
    {
        Resolution = resolution;
        Brightness = brightness;
    }
    
}