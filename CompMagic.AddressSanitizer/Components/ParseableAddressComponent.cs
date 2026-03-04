using CompMagic.AddressSanitizer.Extensions;
using CompMagic.AddressSanitizer.Interfaces;
using System.Linq.Expressions;

namespace CompMagic.AddressSanitizer.Components;

public class ParseableAddressComponent : AddressComponent
{
    internal LinkedListNode<ParseableAddressComponent> Node { get; set; }

    public ParseableAddressComponent(
        string value, 
        Expression<Func<ISanitizableAddress, string>> sourcePropertyExpression, 
        int index, List<AddressSubComponent> subComponents) 
        : base(
            value, 
            index, 
            subComponents, 
            sourcePropertyExpression.GetMemberName())
   {
   }

   public ParseableAddressComponent(
       AddressComponent inputComponent, 
       string propertyName)
       : base(inputComponent.Value, 
           inputComponent.Index, 
           inputComponent.SubComponents, 
           propertyName)
   {
   }

   public ParseableAddressComponent? NextComponent => Node.Next?.Value;
   public ParseableAddressComponent? PreviousComponent => Node.Previous?.Value;


    /// <summary>
    /// Returns an IEnumerable containing the current component and all linked component instances.
    /// </summary>
    /// <returns>IEnumerable&lt;AddressComponent&gt;</returns>
    public IEnumerable<AddressComponent> GetAllLinkedComponents()
   {
       var linkedComponents = new List<ParseableAddressComponent>();
       var visited = new HashSet<AddressComponent>();

       var head = this;

       while (head.PreviousComponent != null && visited.Add(head))
       {
           head = head.PreviousComponent;
       }

       visited.Clear();

       var current = head;
       while (current != null && visited.Add(current))
       {
           linkedComponents.Add(current);
           current = current.NextComponent;
       }

       return linkedComponents;
   }

   /// <summary>
   /// Returns an enumerable containing the current component and all linked component instances with the same 
   /// </summary>
   /// <returns>IEnumerable&lt;AddressComponent&gt;</returns>
   public IEnumerable<AddressComponent> GetAllRelatedComponents() =>
       GetAllLinkedComponents().Where(x => x.PropertyName.Equals(PropertyName));
}