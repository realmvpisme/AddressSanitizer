namespace CompMagic.AddressSanitizer.Tests.TestHelpers.EqualityComparers;

public class StringArrayEqualityComparer : EqualityComparer<string[]>
{
    public override bool Equals(string[]? x, string[]? y)
    {
        if (x == null && y == null)
        {
            return true;
        }

        if (x == null && y != null)
        {
            return false;
        }

        if (x != null && y == null)
        {
            return false;
        }

        foreach (var xValue in x!)
        {
            if (y?.FirstOrDefault(yValue => yValue == xValue) == null)
            {
                return false;
            }
        }

        foreach (var yValue in y!)
        {
            if (x.FirstOrDefault(xValue => xValue == yValue) == null)
            {
                return false;
            }
        }

        return true;
    }

    public override int GetHashCode(string[] obj)
    {
        return obj.Length;
    }
}