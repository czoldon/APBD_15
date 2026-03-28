namespace ConsoleApp1.Items;

public class Camera : Equipment
{
    public string Diameters { set; get; }
    public int MegaPixels { set; get; }
    
    public Camera(string name, string diameters, int megaPixels) 
        : base(name)
    {
        Diameters = diameters;
        MegaPixels = megaPixels;
    }
    
}