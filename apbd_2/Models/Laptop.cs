namespace apbd_2.Models;

public class Laptop : Equipment
{
    public string Processor { get; }
    public int RamGb { get; }

    public Laptop(string name, string manufacturer, string processor, int ramGb)
        : base(name, manufacturer)
    {
        Processor = processor;
        RamGb = ramGb;
    }
}
