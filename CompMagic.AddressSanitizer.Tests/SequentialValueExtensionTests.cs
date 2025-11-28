using CompMagic.AddressSanitizer.Extensions;
using System.Text.RegularExpressions;

namespace CompMagic.AddressSanitizer.Tests;

[TestClass]
public sealed class SequentialValueExtensionTests
{
    [TestMethod]
    public void HasSequentialValue_1_Success()
    {
        var sequentialValues = new List<string> { "NORTH", "WEST" };

        var addressComponents = new List<SequentialValueWrapper<string>>
        {
            new() { Value = "1001" }, new() { Value = "NORTH" }, new() { Value = "WEST" }, new() { Value = "A" },
            new() { Value = "STREET" }
        };

        var filterResults = addressComponents.Where(x => x.HasSequentialValues(p => p.Value, addressComponents, sequentialValues)).ToList();
        Assert.IsNotNull(filterResults);
        Assert.IsTrue(filterResults.Count() == 2);
        Assert.IsTrue(filterResults.ElementAt(0).Value.Equals("NORTH"));
        Assert.IsTrue(filterResults.ElementAt(1).Value.Equals("WEST"));
    }

    [TestMethod]
    public void HasSequentialValue_2_Failure()
    {
        var sequentialValues = new List<string> { "NORTH", "WEST" };

        var addressComponents = new List<SequentialValueWrapper<string>>
        {
            new() { Value = "1001" }, new() { Value = "NORTH" }, new() { Value = "A" },
            new() { Value = "STREET" }
        };

        var filterResults = addressComponents.Where(x => x.HasSequentialValues(p => p.Value, addressComponents, sequentialValues)).ToList();

        Assert.IsNotNull(filterResults);
        Assert.IsTrue(filterResults.Count == 0);
    }

    [TestMethod]
    public void HasSequentialValue_3_Failure()
    {
        var sequentialValues = new List<string> { "SOUTH", "WEST" };


        var addressComponents = new List<SequentialValueWrapper<string>>
        {
            new() { Value = "1001" }, new() { Value = "NORTH" }, new() { Value = "WEST" }, new() { Value = "A" },
            new() { Value = "STREET" }
        };

        var filterResults = addressComponents.Where(x => x.HasSequentialValues(p => p.Value, addressComponents, sequentialValues)).ToList();

        Assert.IsNotNull(filterResults);
        Assert.IsTrue(filterResults.Count == 0);
    }

    [TestMethod]
    public void HasSequentialRegexMatch_1_Success()
    {
        var sequentialRegex = new List<Regex> { new("^[0-9]+$"), new("^[A-Z]{1}$") };
        var addressComponents = new List<SequentialValueWrapper<string>>
        {
            new() { Value = "1001" }, new() {Value = "A" }, new() { Value = "NORTH" }, new() { Value = "WEST" }, new() { Value = "A" },
            new() { Value = "STREET" }
        };

        var filterResults = addressComponents
            .Where(x => x.HasSequentialRegexMatches(p => p.Value, addressComponents, sequentialRegex)).ToList();

        Assert.IsNotNull(filterResults);
        Assert.IsTrue(filterResults.Count == 2);
        Assert.IsTrue(filterResults.ElementAt(0).Value.Equals("1001"));
        Assert.IsTrue(filterResults.ElementAt(1).Value.Equals("A"));
    }

    [TestMethod]
    public void HasSequentialRegexMatch_2_Failed()
    {
        var sequentialRegex = new List<Regex> { new("^[0-9]+$"), new("^[A-Z]{1}$") };
        var addressComponents = new List<SequentialValueWrapper<string>>
        {
            new() {Value = "A" }, new() { Value = "NORTH" }, new() { Value = "WEST" }, new() { Value = "A" },
            new() { Value = "STREET" }
        };

        var filterResults = addressComponents
            .Where(x => x.HasSequentialRegexMatches(p => p.Value, addressComponents, sequentialRegex)).ToList();

        Assert.IsNotNull(filterResults);
        Assert.IsTrue(filterResults.Count == 0);
    }

}

public class SequentialValueWrapper<TKey>
{
    public TKey Value { get; set; }
}

