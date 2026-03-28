namespace ConsoleApp1;

public class Laptop: Equipment
{
    public string Processor { get; set; }
    public string GraphicCard { get; set; }
    public int ramSize { get; set; }

    public Laptop(string name, string processor, string graphicCard, int ramSize) : base(name)
    {
        this.Processor = processor;
        this.GraphicCard = graphicCard;
        this.ramSize = ramSize;
    }
}