using CompMagic.AddressSanitizer.Enums;
using CompMagic.AddressSanitizer.Extensions;
using CompMagic.AddressSanitizer.Tests.TestHelpers;

namespace CompMagic.AddressSanitizer.Tests;

[TestClass]
public class StreetDirectionParserTests
{
    [TestMethod]

    public void ParseStreetDirection_1_Success()
    {
        var addressComponents = new AddressComponentCollection();
        addressComponents
            .AddComponent("1001")
            .AddComponent("SOUTH")
            .AddComponent("WEST")
            .AddComponent("A")
            .AddComponent("ST");

        var parsedDirection = StreetDirectionExtensions.ParseStreetDirection(addressComponents.Components);

        Assert.IsTrue(parsedDirection.HasValue);
        Assert.IsTrue(parsedDirection.Value.Type == StreetDirectionType.Prefix);
        Assert.IsTrue(parsedDirection.Value.Direction == StreetDirection.SW);
        
        var minCharacterIndex = parsedDirection.Value.SubComponents.Min(x => x.CharacterIndex);
        var maxCharacterIndex = parsedDirection.Value.SubComponents.Max(x => x.CharacterIndex);
        Assert.IsTrue(minCharacterIndex == 4);
        Assert.IsTrue(maxCharacterIndex == 12);
    }

    [TestMethod]
    public void ParseStreetDirection_2_Success()
    {
        var addressComponents = new AddressComponentCollection();
        addressComponents
            .AddComponent("501")
            .AddComponent("BIRMINGHAM")
            .AddComponent("ST")
            .AddComponent("SE");

        var parsedDirection = StreetDirectionExtensions.ParseStreetDirection(addressComponents.Components);

        Assert.IsTrue(parsedDirection.HasValue);
        Assert.IsTrue(parsedDirection.Value.Type == StreetDirectionType.Suffix);
        Assert.IsTrue(parsedDirection.Value.Direction == StreetDirection.SE);
        Assert.IsTrue(parsedDirection.Value.SubComponents.Count == 2);
    }


}