namespace CompMagic.AddressSanitizer.Components;

public class AddressComponent : IComparable<AddressComponent>
{
    public AddressComponent(string value, int index, List<AddressSubComponent> subComponents, string propertyName)
    {
        Value = value;
        SubComponents = subComponents;
        Index = index;
        PropertyName = propertyName;
    }

    public string Value { get; set; }
    public int Index { get; set; }
    public List<AddressSubComponent> SubComponents { get; set; }
    public string PropertyName { get; }


    public int CompareTo(AddressComponent? other)
    {
        if (ReferenceEquals(this, other)) return 0;
        if (other is null) return 1;
        AddressSubComponent? firstLocalSubComponent = SubComponents.OrderBy(x => x.CharacterIndex).FirstOrDefault();
        AddressSubComponent? firstComparableSubComponent = other.SubComponents.OrderBy(x => x.CharacterIndex).FirstOrDefault();

        if (!firstLocalSubComponent.HasValue && firstComparableSubComponent.HasValue) return 0;
        if (!firstLocalSubComponent.HasValue && !firstComparableSubComponent.HasValue) return 0;
        if (firstLocalSubComponent.HasValue !&& firstComparableSubComponent.HasValue) return 1;
        return firstLocalSubComponent.Value.CharacterIndex > firstComparableSubComponent.Value.CharacterIndex ? 1 : 0;
    }
}