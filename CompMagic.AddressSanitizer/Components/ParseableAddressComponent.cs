using CompMagic.AddressSanitizer.Models;


namespace CompMagic.AddressSanitizer.Components;

public class ParseableAddressComponent : AddressComponent<string>
{
   public ParseableAddressComponent(string value, int index, List<AddressSubComponent> subComponents) : base(value, index, subComponents)
   {
   }

   public ParseableAddressComponent(AddressComponent<string> inputComponent, string propertyName) : base(inputComponent.Value, inputComponent.Index, inputComponent.SubComponents)
   {
       PropertyName = propertyName;
   }
   public string PropertyName { get; }

}