namespace apbd_2.Models;

public class Camera : Equipment
{
    public double Megapixels { get; }
    public bool HasVideoMode { get; }

    public Camera(string name, string manufacturer, double megapixels, bool hasVideoMode)
        : base(name, manufacturer)
    {
        Megapixels = megapixels;
        HasVideoMode = hasVideoMode;
    }
}
