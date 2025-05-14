using CompMagic.AddressSanitizer.Enums;
using CompMagic.AddressSanitizer.Models;


namespace CompMagic.AddressSanitizer.Components;

public class ParseableAddressComponent : AddressComponent<string>
{
    public SortedSet<TargetEvaluationScore> TargetEvaluationScores { get; set; } = [];
   public ParseableAddressComponent(string value, int index, List<AddressSubComponent> subComponents) : base(value, index, subComponents)
   {
   }

   public ParseableAddressComponent(AddressComponent<string> inputComponent) : base(inputComponent.Value, inputComponent.Index, inputComponent.SubComponents)
   {
   }
   public string PropertyName { get; }
}