namespace CompMagic.AddressSanitizer.Components;

public class ParseableAddressComponent : AddressComponent<string?>
{
   public required string SourcePropertyName { get; set; } 
   public bool HasValue => Value != null;
   
}