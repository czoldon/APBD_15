namespace ConsoleApp1.Items;

public class Laptop: Equipment
{
    public string Processor { get; set; }
    public string GraphicCard { get; set; }
    public int RamSize { get; set; }

    public Laptop(string name, string processor, string graphicCard, int ramSize) 
        : base(name)
    {
        Processor = processor;
        GraphicCard = graphicCard;
        RamSize = ramSize;
    }
}