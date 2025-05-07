using System.Linq.Expressions;
using System.Text.RegularExpressions;

namespace CompMagic.AddressSanitizer.Extensions.BidirectionalEnumerator;

public interface IBidirectionalEnumerator<TEntity> : IEnumerator<TEntity>
{
    /// <summary>
    /// Advances the enumerator to the previous element of the collection.
    /// </summary>
    /// <returns>Returns true if the enumerator successfully advances to the previous element. Returns false if the beginning of the collection has already been reached.</returns>
    bool MovePrevious();

    int? CurrentIndex { get; }
    bool AtCollectionEnd { get; }
    bool AtCollectionStart { get; }

    bool FindNext<TKey>(Expression<Func<TEntity, TKey>> propertyExpression, TKey findByValue)
        where TKey : IConvertible?;

    bool FindNext(Expression<Func<TEntity, string>> propertyExpression, Regex findByRegularExpression);

    bool FindNext(Expression<Func<TEntity, bool>> findByExpression);

    bool FindPrevious<TKey>(Expression<Func<TEntity, TKey>> propertyExpression, TKey findByValue)
        where TKey : IConvertible?;

    bool FindPrevious(Expression<Func<TEntity, string>> propertyExpression, Regex findByRegularExpression);
    bool FindPrevious(Expression<Func<TEntity, bool>> findByExpression);
    bool FindNext<TKey>(TKey findByValue)
        where TKey : TEntity, IConvertible?;

    bool FindPrevious<TKey>(TKey findByValue)
        where TKey : TEntity, IConvertible?;
    bool SetCurrentIndex(int index);
}