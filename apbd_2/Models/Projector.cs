namespace apbd_2.Models;

public class Projector : Equipment
{
    public int BrightnessLumens { get; }
    public string Resolution { get; }

    public Projector(string name, string manufacturer, int brightnessLumens, string resolution)
        : base(name, manufacturer)
    {
        BrightnessLumens = brightnessLumens;
        Resolution = resolution;
    }
}
