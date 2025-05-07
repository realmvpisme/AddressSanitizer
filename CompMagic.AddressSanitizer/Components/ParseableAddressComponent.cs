using CompMagic.AddressSanitizer.Enums;

namespace CompMagic.AddressSanitizer.Components;

internal class ParseableAddressComponent : AddressComponent<string>
{
   public ParseableAddressComponent(string value, List<AddressSubComponent> subComponents, AddressComponentType sourceType, int index) : base(value, index, subComponents)
   {
      SourceType = sourceType;
   }

   public ParseableAddressComponent(AddressComponent<string> inputComponent, AddressComponentType sourceType) : base(inputComponent.Value, inputComponent.Index, inputComponent.SubComponents)
   {
      SourceType = sourceType;
   }
   public AddressComponentType SourceType { get; } 
}