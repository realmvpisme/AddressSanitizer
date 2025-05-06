namespace CompMagic.AddressSanitizer.Components;

public class AddressComponent<TValue>
where TValue : IConvertible?
{
    public required TValue Value { get; set; }
    public required List<AddressSubComponent> SubComponents { get; set; }
}