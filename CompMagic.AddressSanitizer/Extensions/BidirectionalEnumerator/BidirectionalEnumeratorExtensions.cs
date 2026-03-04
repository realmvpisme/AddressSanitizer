namespace CompMagic.AddressSanitizer.Extensions.BidirectionalEnumerator;

public static class BidirectionalEnumeratorExtensions
{
    public static IBidirectionalEnumerator<TEntity> GetBidirectionalEnumerator<TEntity>(
        this IEnumerable<TEntity> enumerable)
    {
        return new BidirectionalEnumerator<TEntity>(enumerable);
    }
}