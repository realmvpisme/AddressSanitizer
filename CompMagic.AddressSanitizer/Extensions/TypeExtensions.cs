using System.Diagnostics.Contracts;
using System.Linq.Expressions;
using System.Reflection;

namespace CompMagic.AddressSanitizer.Extensions;

public static class TypeExtensions
{
    public static bool IsPropertyNullable<TEntity, TKey>(this TEntity entity, Expression<Func<TEntity, TKey>> propertyExpression)
    {
        var nullabilityInfoContext = new NullabilityInfoContext();
        var nullabilityInfo = nullabilityInfoContext.Create(propertyExpression.ToPropertyInfo());
        return nullabilityInfo.ReadState == NullabilityState.Nullable;
    }

    public static bool IsPropertyNullable(this Type entityType,
        string propertyName)
    {
        var selectedProperty = entityType.GetProperty(propertyName);
        if (selectedProperty == null)
        {
            throw new InvalidOperationException(
                $"Type {entityType.Name} does not contain a property with name {propertyName}.");
        }
        var nullabilityInfoContext = new NullabilityInfoContext();
        var nullabilityInfo = nullabilityInfoContext.Create(selectedProperty);
        return nullabilityInfo.ReadState == NullabilityState.Nullable;
    }

}