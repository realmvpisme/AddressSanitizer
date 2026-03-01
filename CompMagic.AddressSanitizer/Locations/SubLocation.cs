namespace CompMagic.AddressSanitizer.Locations;

public class SubLocation(int id, string code, string name, ISO31662Location parentLocation)
    : ISO31662Location(id, code, name)
{
    public ISO31662Location ParentLocation { get; } = parentLocation;
}