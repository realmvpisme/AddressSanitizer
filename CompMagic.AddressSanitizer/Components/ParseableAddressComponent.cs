using CompMagic.AddressSanitizer.Models;


namespace CompMagic.AddressSanitizer.Components;

public class ParseableAddressComponent : AddressComponent<string>
{
    public ParseableAddressComponent? NextComponent { get; init; }
    public ParseableAddressComponent? PreviousComponent { get; set; }
   public ParseableAddressComponent(string value, int index, List<AddressSubComponent> subComponents) : base(value, index, subComponents)
   {
   }

   public ParseableAddressComponent(AddressComponent<string> inputComponent, string propertyName, ParseableAddressComponent? previousComponent = null, ParseableAddressComponent? nextComponent = null) : base(inputComponent.Value, inputComponent.Index, inputComponent.SubComponents)
   {
       PropertyName = propertyName;
       NextComponent = nextComponent;
       PreviousComponent = previousComponent;
   }
   public string PropertyName { get; }

}