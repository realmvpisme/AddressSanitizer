using CompMagic.AddressSanitizer.Extensions.BidirectionalEnumerator;
using System.Linq.Expressions;
using System.Text.RegularExpressions;

namespace CompMagic.AddressSanitizer.Extensions;

public static class EnumerableExtensions
{
    public static IEnumerable<T> WhereIf<T>(this IEnumerable<T> source, bool condition,
        Func<T, bool> predicate)
    {
        return condition ? source.Where(predicate) : source;
    }


    /// <summary>
    /// Returns a collection of entities where the specified string property values match the specified string values in sequential order.
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    /// <param name="enumerable"></param>
    /// <param name="matchPropertyExpression">The property to search for matchable values.</param>
    /// <param name="sequentialSearchValues">The string values to match.</param>
    /// <param name="indexPropertyExpression">The property to use for indexing. Must be of type (int). Will use the enumerable index if null.</param>
    /// <returns></returns>
    public static Dictionary<int, IEnumerable<(int Index, TEntity Item)>> GetSequentialValueMatches<TEntity, TKey>(
        this IEnumerable<TEntity> enumerable,
        Expression<Func<TEntity, TKey>> matchPropertyExpression, List<TKey> sequentialSearchValues,
        Expression<Func<TEntity, int>>? indexPropertyExpression = null)
        where TKey : IConvertible? => getSequentialValueMatches(enumerable, matchPropertyExpression,
        sequentialSearchValues,
        indexPropertyExpression);

    private static Dictionary<int, IEnumerable<(int Index, TEntity Item)>> getSequentialValueMatches<TEntity, TKey>(
        IEnumerable<TEntity> enumerable,
        Expression<Func<TEntity, TKey>> matchPropertyExpression, List<TKey> sequentialSearchValues,
        Expression<Func<TEntity, int>>? indexPropertyExpression = null)
        where TKey : IConvertible?
    {
        var results = new Dictionary<int, IEnumerable<(int Index, TEntity Item)>>();

        if (!sequentialSearchValues.Any())
        {
            return results;
        }


        var inputValueEnumerator = enumerable.GetBidirectionalEnumerator();
        var searchStringEnumerator = sequentialSearchValues.GetBidirectionalEnumerator();

        int resultIndex = 0;

        while (searchStringEnumerator.MoveNext())
        {
            var matches = new List<(int Index, TEntity Item)>();

            inputValueEnumerator.FindNext(matchPropertyExpression, searchStringEnumerator.Current);

            // No Matches exist
            if (inputValueEnumerator.Current == null || !inputValueEnumerator.CurrentIndex.HasValue)
            {
                continue;
            }

            //Only one search value exists. Return the first match.
            if (sequentialSearchValues.Count == 1)
            {
                var index = indexPropertyExpression?.GetValue(inputValueEnumerator.Current) ??
                            inputValueEnumerator.CurrentIndex.Value;
                matches.Add((index, inputValueEnumerator.Current));
                results.Add(resultIndex, matches);
                return results;
            }

            //Potential for multiple starting search matches to exist.
            var startingSearchMatches = new List<(int Index, TEntity Item)>
                { (inputValueEnumerator.CurrentIndex.Value, inputValueEnumerator.Current) };
            while (inputValueEnumerator.FindNext(matchPropertyExpression, searchStringEnumerator.Current))
            {
                startingSearchMatches.Add((inputValueEnumerator.CurrentIndex.Value, inputValueEnumerator.Current));
            }

            foreach (var startingSearch in startingSearchMatches)
            {
                var matchSuccess = tryGetSequentialMatches(startingSearch, enumerable, sequentialSearchValues,
                    matchPropertyExpression, out IEnumerable<(int Index, TEntity Item)>? searchMatches);

                if (!matchSuccess)
                {
                    continue;
                }

                foreach (var match in searchMatches ?? [])
                {
                    var index = indexPropertyExpression?.GetValue(match.Item) ?? match.Index;
                    matches.Add((index, match.Item));
                }

                if (matches.Any())
                {
                    results.Add(resultIndex, matches);
                    resultIndex++;
                }
            }
        }

        return results;
    }

    /// <summary>
    /// Returns a collection of entities where the specified string property values match the specified regular expressions in sequential order.
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="enumerable"></param>
    /// <param name="matchPropertyExpression"></param>
    /// <param name="sequentialRegularExpressions"></param>
    /// <param name="indexPropertyExpression"></param>
    /// <returns></returns>
    public static Dictionary<int, IEnumerable<(int Index, TEntity Item)>> GetSequentialRegexMatches<TEntity>(
        this IEnumerable<TEntity> enumerable,
        Expression<Func<TEntity, string>> matchPropertyExpression, List<Regex> sequentialRegularExpressions,
        Expression<Func<TEntity, int>>? indexPropertyExpression = null) => getSequentialRegexMatches(enumerable, matchPropertyExpression, sequentialRegularExpressions,
        indexPropertyExpression);
    private static Dictionary<int, IEnumerable<(int Index, TEntity Item)>> getSequentialRegexMatches<TEntity>(
        IEnumerable<TEntity> enumerable,
        Expression<Func<TEntity, string>> matchPropertyExpression, List<Regex> sequentialRegularExpressions,
        Expression<Func<TEntity, int>>? indexPropertyExpression = null)
    {
          var results = new Dictionary<int, IEnumerable<(int Index, TEntity Item)>>();

        if (!sequentialRegularExpressions.Any())
        {
            return results;
        }


        var inputValueEnumerator = enumerable.GetBidirectionalEnumerator();
        var regexMatchEnumerator = sequentialRegularExpressions.GetBidirectionalEnumerator();

        int resultIndex = 0;

        while (regexMatchEnumerator.MoveNext())
        {
            var matches = new List<(int Index, TEntity Item)>();

            inputValueEnumerator.FindNext(matchPropertyExpression, regexMatchEnumerator.Current);

            // No Matches exist
            if (inputValueEnumerator.Current == null || !inputValueEnumerator.CurrentIndex.HasValue)
            {
                continue;
            }

            //Only one search value exists. Return the first match.
            if (sequentialRegularExpressions.Count == 1)
            {
                var index = indexPropertyExpression?.GetValue(inputValueEnumerator.Current) ?? inputValueEnumerator.CurrentIndex.Value;
                matches.Add((index, inputValueEnumerator.Current));
                results.Add(resultIndex, matches);
                return results;
            }

            //Potential for multiple starting search matches to exist.
            var startingSearchMatches = new List<(int Index, TEntity Item)> { (inputValueEnumerator.CurrentIndex.Value, inputValueEnumerator.Current) };
            while (inputValueEnumerator.FindNext(matchPropertyExpression, regexMatchEnumerator.Current))
            {
                startingSearchMatches.Add((inputValueEnumerator.CurrentIndex.Value, inputValueEnumerator.Current));
            }

            foreach (var startingSearch in startingSearchMatches)
            {
                var matchSuccess = tryGetSequentialMatches(startingSearch, enumerable, sequentialRegularExpressions,
                    matchPropertyExpression, out IEnumerable<(int Index, TEntity Item)>? searchMatches);

                if (!matchSuccess)
                {
                    continue;
                }

                foreach (var match in searchMatches ?? [])
                {
                    var index = indexPropertyExpression?.GetValue(match.Item) ?? match.Index;
                    matches.Add((index, match.Item));
                }

                if (matches.Any())
                {
                    results.Add(resultIndex, matches);
                    resultIndex++;
                }
            }
        }

        return results;
    }


    public static bool HasSequentialValues<TEntity, TKey>(this TEntity entity, Expression<Func<TEntity, TKey>> targetPropertyExpression,
        IEnumerable<TEntity> sourceEntities, IEnumerable<TKey> sequentialValues)
    where TKey : IConvertible?
    {
        var sequentialValueEnumerator = sequentialValues.GetBidirectionalEnumerator();
        var sourceEntityEnumerator = sourceEntities.GetBidirectionalEnumerator();

        var currentPropertyValue = targetPropertyExpression.GetValue(entity);
        if (currentPropertyValue == null || !sequentialValueEnumerator.FindNext(currentPropertyValue) || !sourceEntityEnumerator.FindNext(targetPropertyExpression, currentPropertyValue))
        {
            return false;
        }

        while (sequentialValueEnumerator.MoveNext())
        {
            if (!sourceEntityEnumerator.MoveNext() ||
                !targetPropertyExpression.GetValue(sourceEntityEnumerator.Current).Equals(sequentialValueEnumerator.Current))
            {
                return false;
            }
        }

        sequentialValueEnumerator.Reset();
        sequentialValueEnumerator.FindNext(currentPropertyValue);
        sourceEntityEnumerator.Reset();
        sourceEntityEnumerator.FindNext(targetPropertyExpression, currentPropertyValue);

        while (sequentialValueEnumerator.MovePrevious())
        {
            if (!sourceEntityEnumerator.MovePrevious() ||
                !targetPropertyExpression.GetValue(sourceEntityEnumerator.Current).Equals(sequentialValueEnumerator.Current))
            {
                return false;
            }
        }

        return true;
    }

    public static bool HasSequentialRegexMatches<TEntity>(this TEntity entity,
        Expression<Func<TEntity, string>> targetPropertyExpression, IEnumerable<TEntity> sourceEntities,
        IEnumerable<Regex> regularExpressionsToMatch)
    {
        var regexEnumerator = regularExpressionsToMatch.GetBidirectionalEnumerator();
        var sourceEntityEnumerator = sourceEntities.GetBidirectionalEnumerator();

        var currentPropertyValue = targetPropertyExpression.GetValue(entity);
        if (string.IsNullOrEmpty(currentPropertyValue) || !sourceEntityEnumerator.FindNext(entity))
        {
            return false;
        }
        
        if (!regexEnumerator.FindNext(x => x.IsMatch(currentPropertyValue)))
        {
            return false;
        }

        while (regexEnumerator.MoveNext())
        {
            if (!sourceEntityEnumerator.MoveNext()
                || !regexEnumerator.Current.IsMatch(targetPropertyExpression.GetValue(sourceEntityEnumerator.Current)!))
            {
                return false;
            }
        }

        regexEnumerator.Reset();
        regexEnumerator.FindNext(x => x.IsMatch(currentPropertyValue));
        sourceEntityEnumerator.Reset();
        sourceEntityEnumerator.FindNext(entity);

        while (regexEnumerator.MovePrevious())
        {
            if (!sourceEntityEnumerator.MovePrevious() ||
                !regexEnumerator.Current.IsMatch(targetPropertyExpression.GetValue(sourceEntityEnumerator.Current)!))
            {
                return false;
            }
        }

        return true;
    }

    private static bool tryGetSequentialMatches<TEntity>((int Index, TEntity Item) startValue, IEnumerable<TEntity> enumerable, List<Regex> sequentialRegularExpressions, Expression<Func<TEntity, string>> matchPropertyExpression, out IEnumerable<(int Index, TEntity Item)>? matches)
    {
        var results = new List<(int Index, TEntity Item)>();

        var inputValueEnumerator = enumerable.GetBidirectionalEnumerator();
        var regexMatchEnumerator = sequentialRegularExpressions.GetBidirectionalEnumerator();

        _ = regexMatchEnumerator.MoveNext();
        _ = inputValueEnumerator.SetCurrentIndex(startValue.Index);
        results.Add((inputValueEnumerator.CurrentIndex!.Value, inputValueEnumerator.Current));

        while (regexMatchEnumerator.MoveNext() && inputValueEnumerator.MoveNext()
                                                    && matchPropertyExpression.GetValue(inputValueEnumerator.Current) != null
                                                    && regexMatchEnumerator.Current!.IsMatch(matchPropertyExpression
                                                            .GetValue(inputValueEnumerator.Current))
                                                    && inputValueEnumerator.CurrentIndex.HasValue)
        {
            results.Add((inputValueEnumerator.CurrentIndex.Value, inputValueEnumerator.Current));
        }

        if (sequentialRegularExpressions.Count == results.Count)
        {
            matches = results;
            return true;
        }

        matches = null;
        return false;

    }

    private static bool tryGetSequentialMatches<TEntity, TKey>((int Index, TEntity Item) startValue, IEnumerable<TEntity> enumerable, List<TKey> sequentialSearchValues, Expression<Func<TEntity, TKey>> matchPropertyExpression, out IEnumerable<(int Index, TEntity Item)>? matches)
        where TKey : IConvertible?
    {
        var results = new List<(int Index, TEntity Item)>();

        var inputValueEnumerator = enumerable.GetBidirectionalEnumerator();
        var searchStringEnumerator = sequentialSearchValues.GetBidirectionalEnumerator();

        _ = searchStringEnumerator.MoveNext();
        _ = inputValueEnumerator.SetCurrentIndex(startValue.Index);
        results.Add((inputValueEnumerator.CurrentIndex!.Value, inputValueEnumerator.Current));

        while (searchStringEnumerator.MoveNext() && inputValueEnumerator.MoveNext()
                                                 && matchPropertyExpression
                                                     .GetValue(inputValueEnumerator.Current)
                                                     ?.Equals(searchStringEnumerator.Current) == true
                                                 && inputValueEnumerator.CurrentIndex.HasValue)
        {
            results.Add((inputValueEnumerator.CurrentIndex.Value, inputValueEnumerator.Current));
        }

        if (sequentialSearchValues.Count == results.Count)
        {
            matches = results;
            return true;
        }

        matches = null;
        return false;

    }
}