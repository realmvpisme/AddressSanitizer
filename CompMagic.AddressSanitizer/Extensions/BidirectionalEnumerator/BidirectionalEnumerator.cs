using System.Collections;
using System.Linq.Expressions;
using System.Text.RegularExpressions;

namespace CompMagic.AddressSanitizer.Extensions.BidirectionalEnumerator;

public class BidirectionalEnumerator<TEntity> : IBidirectionalEnumerator<TEntity>
{
    private object? _current;
    private TEntity? _current1;
    private IEnumerable<EnumerableItemWrapper<TEntity>> _entities;

    public BidirectionalEnumerator(IEnumerable<TEntity> entities)
    {
        _entities = EnumerableItemWrapper<TEntity>.CreateFromIndexedEnumerable(entities.Index());
        CurrentIndex = null;
    }

    public bool AtCollectionEnd { get; private set; }
    public bool AtCollectionStart { get; private set; } = true;
    public int? CurrentIndex { get; private set; }

    public bool FindNext<TKey>(Expression<Func<TEntity, TKey>> propertyExpression, TKey findByValue)
        where TKey : IConvertible?
    {
        var nextValue = _entities.FirstOrDefault(x =>
        {
            var propertyValue = x == null ? default : propertyExpression.GetValue(x.Item);
            return propertyValue != null
                   && propertyValue.Equals(findByValue)
                   && (CurrentIndex == null || x?.Index > CurrentIndex);
        });


        AtCollectionStart = false;
        _current = _current1 = nextValue != null ? nextValue.Item : default;
        CurrentIndex = nextValue?.Index;
        AtCollectionEnd = CurrentIndex == null;


        return !AtCollectionEnd;
    }

    public bool FindNext(Expression<Func<TEntity, string>> propertyExpression, Regex findByRegularExpression)
    {
        var nextValue = _entities.FirstOrDefault(x =>
        {
            var propertyValue = x == null ? default : propertyExpression.GetValue(x.Item);
            return propertyValue != null
                   && findByRegularExpression.IsMatch(propertyValue)
                   && (CurrentIndex == null || x?.Index > CurrentIndex);
        });


        AtCollectionStart = false;
        _current = _current1 = nextValue != null ? nextValue.Item : default;
        CurrentIndex = nextValue?.Index;
        AtCollectionEnd = CurrentIndex == null;


        return !AtCollectionEnd;
    }

    public bool FindNext(Expression<Func<TEntity, bool>> findByExpression)
    {
        var nextValue = _entities.FirstOrDefault(x => x.Item != null
                                                      && findByExpression.Compile().Invoke(x.Item)
                                                      && (CurrentIndex == null || x.Index > CurrentIndex));

        AtCollectionStart = false;
        _current = _current1 = nextValue != null ? nextValue.Item : default;
        CurrentIndex = nextValue?.Index;
        AtCollectionEnd = CurrentIndex == null;

        return !AtCollectionEnd;
    }


    public bool FindPrevious<TKey>(Expression<Func<TEntity, TKey>> propertyExpression, TKey findByValue)
        where TKey : IConvertible?
    {
        if (AtCollectionStart) return false;

        var previousValue = _entities.FirstOrDefault(x =>
        {
            var propertyValue = x != null ? propertyExpression.GetValue(x.Item) : default;
            return propertyValue != null
                   && propertyValue.Equals(findByValue)
                   && (CurrentIndex == null || x?.Index < CurrentIndex);
        });

        AtCollectionEnd = false;
        _current = _current1 = previousValue != null ? previousValue.Item : default;
        CurrentIndex = previousValue?.Index;
        AtCollectionStart = CurrentIndex == null;

        return !AtCollectionStart;
    }

    public bool FindPrevious(Expression<Func<TEntity, string>> propertyExpression, Regex findByRegularExpression)
    {
        if (AtCollectionStart) return false;

        var previousValue = _entities.FirstOrDefault(x =>
        {
            var propertyValue = x != null ? propertyExpression.GetValue(x.Item) : default;
            return propertyValue != null
                   && findByRegularExpression.IsMatch(propertyValue)
                   && (CurrentIndex == null || x?.Index < CurrentIndex);
        });

        AtCollectionEnd = false;
        _current = _current1 = previousValue != null ? previousValue.Item : default;
        CurrentIndex = previousValue?.Index;
        AtCollectionStart = CurrentIndex == null;

        return !AtCollectionStart;
    }

    public bool FindPrevious(Expression<Func<TEntity, bool>> findByExpression)
    {
        var previousValue = _entities.FirstOrDefault(x => x.Item != null
                                                          && findByExpression.Compile().Invoke(x.Item)
                                                          && (CurrentIndex == null || x.Index < CurrentIndex));

        AtCollectionEnd = false;
        _current = _current1 = previousValue != null ? previousValue.Item : default;
        CurrentIndex = previousValue?.Index;
        AtCollectionStart = CurrentIndex == null;

        return !AtCollectionStart;
    }

    public bool FindNext<TKey>(TKey findByValue)
        where TKey : TEntity, IConvertible?
    {
        if (AtCollectionEnd) return false;

        var nextValue = _entities
            .Where(x => x != null && x.Item!.Equals(findByValue))
            .WhereIf(CurrentIndex != null, x => x?.Index > CurrentIndex)
            .FirstOrDefault();

        AtCollectionStart = false;
        _current = _current1 = nextValue != null ? nextValue.Item : default;
        CurrentIndex = nextValue?.Index;

        AtCollectionEnd = CurrentIndex == null;
        return !AtCollectionEnd;
    }

    public bool FindPrevious<TKey>(TKey findByValue)
        where TKey : TEntity, IConvertible?
    {
        if (AtCollectionStart) return false;

        var previousValue = _entities.Where(x => x != null && x.Item != null
                                                           && x.Item.Equals(findByValue))
            .WhereIf(CurrentIndex != null, x => x?.Index < CurrentIndex)
            .FirstOrDefault();

        AtCollectionEnd = false;
        _current = _current1 = previousValue != null ? previousValue.Item : default;
        CurrentIndex = previousValue?.Index;

        AtCollectionStart = CurrentIndex == null;
        return !AtCollectionStart;
    }

    public bool SetCurrentIndex(int index)
    {
        if (index < 0 || index > _entities.Count() - 1) return false;

        var currentEntity = _entities.ElementAt(index);
        _current = _current1 = currentEntity!.Item;
        CurrentIndex = currentEntity.Index;
        AtCollectionEnd = AtCollectionStart = false;

        return true;
    }

    public bool MovePrevious()
    {
        if (!_entities.Any() || AtCollectionStart) return false;

        var previousIndex = (CurrentIndex ?? 0) - 1;

        if (previousIndex < 0)
        {
            _current = _current1 = default;
            CurrentIndex = null;
            AtCollectionStart = true;
            return false;
        }

        var previousValue = _entities.FirstOrDefault(x => x.Index == previousIndex);


        _current = _current1 = previousValue != null ? previousValue.Item : default;
        CurrentIndex = previousValue?.Index;
        AtCollectionEnd = false;

        return true;
    }

    public bool MoveNext()
    {
        if (!_entities.Any() || AtCollectionEnd) return false;

        var nextIndex = CurrentIndex.HasValue ? CurrentIndex.Value + 1 : 0;
        if (nextIndex > _entities.Count() - 1)
        {
            _current = _current1 = default;
            CurrentIndex = null;
            AtCollectionEnd = true;
            return false;
        }

        var nextValue = _entities.FirstOrDefault(x => x.Index == nextIndex);


        _current = _current1 = nextValue != null ? nextValue.Item : default;
        CurrentIndex = nextValue?.Index;
        AtCollectionStart = false;

        return true;
    }

    public void Reset()
    {
        _current = _current1 = default;
        CurrentIndex = null;
        AtCollectionStart = true;
        AtCollectionEnd = false;
    }

    TEntity? IEnumerator<TEntity?>.Current => _current1;

    object? IEnumerator.Current => _current;

    public void Dispose()
    {
        _entities = [];
        _current = default(TEntity);
        _current1 = default;
        CurrentIndex = null;
    }
}

internal class EnumerableItemWrapper<TEntity>
{
    internal EnumerableItemWrapper(int index, TEntity item)
    {
        Index = index;
        Item = item;
    }

    public int Index { get; set; }
    public TEntity? Item { get; set; }

    public static IEnumerable<EnumerableItemWrapper<TEntity>> CreateFromIndexedEnumerable(
        IEnumerable<(int Index, TEntity Item)> source)
    {
        return source.Select(item => new EnumerableItemWrapper<TEntity>(item.Index, item.Item)).ToList();
    }
}