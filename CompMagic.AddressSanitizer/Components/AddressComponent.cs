namespace CompMagic.AddressSanitizer.Components;

public class AddressComponent<TValue>
where TValue : IConvertible?
{
    public AddressComponent(TValue value, int index, List<AddressSubComponent> subComponents)
    {
        Value = value;
        SubComponents = subComponents;
        Index = index;
    }


    public TValue Value { get; set; }
    public int Index { get; set; }
    public List<AddressSubComponent> SubComponents { get; set; }
}