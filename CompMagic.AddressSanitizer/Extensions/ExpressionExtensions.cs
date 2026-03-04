using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.InteropServices;

namespace CompMagic.AddressSanitizer.Extensions;

internal static class ExpressionExtensions
{
    public static string GetMemberName<TEntity, TKey>(this Expression<Func<TEntity, TKey>> memberExpression)
    {
        var expr = (MemberExpression?) memberExpression.Body;
        if (expr == null)
        {
            throw new InvalidComObjectException($"Failed to get member name for type {typeof(TEntity)}.");
        }
        var property = (PropertyInfo)expr.Member;
        return property.Name;
    }

  
    public static PropertyInfo ToPropertyInfo<TEntity, TKey>(this Expression<Func<TEntity, TKey>> memberExpression)
    {
        return typeof(TEntity).GetProperty(memberExpression.GetMemberName())!;
    }

    public static TKey? GetValue<TEntity, TKey>(this Expression<Func<TEntity, TKey>> memberExpression, TEntity? entity)

    {
        if (entity == null)
        {
            return default;
        }
        var property = memberExpression.ToPropertyInfo();

        var value = (TKey?)property.GetValue(entity);

        return value;
    }
}