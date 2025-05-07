namespace CompMagic.AddressSanitizer.Extensions;

internal static class IntegerExtensions
{
    public static int Median(this List<int> arr)
    {
        arr.Sort();
        int mid = arr.Count / 2;
        int median = 0;
        if (mid % 2 != 0)
        {
            median = arr[mid];
        }
        else
        {
            median = (arr[mid] + arr[mid + 1]) / 2;
        }

        return median;
    }
}