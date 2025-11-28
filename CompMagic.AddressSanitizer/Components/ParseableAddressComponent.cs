using System.Linq.Expressions;
using CompMagic.AddressSanitizer.Extensions;
using CompMagic.AddressSanitizer.Interfaces;

namespace CompMagic.AddressSanitizer.Components;

public class ParseableAddressComponent : AddressComponent<string>
{
    public ParseableAddressComponent? NextComponent { get; }
    public ParseableAddressComponent? PreviousComponent { get; }
    public string PropertyName { get; }


    public ParseableAddressComponent(string value, Expression<Func<ISanitizableAddress, string>> sourcePropertyExpression, int index, List<AddressSubComponent> subComponents) : base(value, index, subComponents)
   {
       PropertyName = sourcePropertyExpression.GetMemberName();
   }

   public ParseableAddressComponent(AddressComponent<string> inputComponent, string propertyName, ParseableAddressComponent? previousComponent = null, ParseableAddressComponent? nextComponent = null) : base(inputComponent.Value, inputComponent.Index, inputComponent.SubComponents)
   {
       PropertyName = propertyName;
       NextComponent = nextComponent;
       PreviousComponent = previousComponent;
   }
}