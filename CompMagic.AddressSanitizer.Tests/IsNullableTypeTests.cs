using CompMagic.AddressSanitizer.Components;
using CompMagic.AddressSanitizer.Extensions;
using CompMagic.AddressSanitizer.Interfaces;

namespace CompMagic.AddressSanitizer.Tests;

[TestClass]
public class IsNullableTypeTests
{
    private ISanitizedAddress _testSubject = new SanitizedAddress();

    [TestMethod]
    public void NullableTypeTests_Instance()
    {
        Assert.IsFalse(_testSubject.IsPropertyNullable(x => x.HouseNumber));
        Assert.IsTrue(_testSubject.IsPropertyNullable(x => x.StreetDirectionPrefix));
        Assert.IsFalse(_testSubject.IsPropertyNullable(x => x.Street));
        Assert.IsTrue(_testSubject.IsPropertyNullable(x => x.StreetDirectionSuffix));
        Assert.IsTrue(_testSubject.IsPropertyNullable(x => x.StreetSuffix));
        Assert.IsTrue(_testSubject.IsPropertyNullable(x => x.Unit));
        Assert.IsTrue(_testSubject.IsPropertyNullable(x => x.Building));
        Assert.IsTrue(_testSubject.IsPropertyNullable(x => x.Floor));
        Assert.IsFalse(_testSubject.IsPropertyNullable(x => x.City));
        Assert.IsFalse(_testSubject.IsPropertyNullable(x => x.StateOrProvince));
        Assert.IsFalse(_testSubject.IsPropertyNullable(x => x.StateOrProvince));
        Assert.IsFalse(_testSubject.IsPropertyNullable(x => x.PostalCode));
        Assert.IsFalse(_testSubject.IsPropertyNullable(x => x.Country));
        Assert.IsFalse(_testSubject.IsPropertyNullable(x => x.Country));
        Assert.IsFalse(_testSubject.IsPropertyNullable(x => x.Formatted));
    }

    [TestMethod]
    public void NullableTypeTests_Type()
    {
        Assert.IsFalse(typeof(ISanitizedAddress).IsPropertyNullable(nameof(ISanitizedAddress.HouseNumber)));
        Assert.IsTrue(typeof(ISanitizedAddress).IsPropertyNullable(nameof(ISanitizedAddress.StreetDirectionPrefix)));
        Assert.IsFalse(typeof(ISanitizedAddress).IsPropertyNullable(nameof(ISanitizableAddress.Street)));
        Assert.IsTrue(typeof(ISanitizedAddress).IsPropertyNullable(nameof(ISanitizedAddress.StreetDirectionSuffix)));
        Assert.IsTrue(typeof(ISanitizedAddress).IsPropertyNullable(nameof(ISanitizedAddress.StreetSuffix)));
        Assert.IsTrue(typeof(ISanitizedAddress).IsPropertyNullable(nameof(ISanitizableAddress.Unit)));
        Assert.IsTrue(typeof(ISanitizedAddress).IsPropertyNullable(nameof(ISanitizableAddress.Building)));
        Assert.IsTrue(typeof(ISanitizedAddress).IsPropertyNullable(nameof(ISanitizableAddress.Floor)));
        Assert.IsFalse(typeof(ISanitizedAddress).IsPropertyNullable(nameof(ISanitizedAddress.City)));
        Assert.IsFalse(typeof(ISanitizedAddress).IsPropertyNullable(nameof(ISanitizedAddress.StateOrProvince)));
        Assert.IsFalse(typeof(ISanitizedAddress).IsPropertyNullable(nameof(ISanitizedAddress.StateOrProvince)));
        Assert.IsFalse(typeof(ISanitizedAddress).IsPropertyNullable(nameof(ISanitizedAddress.PostalCode)));
        Assert.IsFalse(typeof(ISanitizedAddress).IsPropertyNullable(nameof(ISanitizedAddress.Country)));
        Assert.IsFalse(typeof(ISanitizedAddress).IsPropertyNullable(nameof(ISanitizedAddress.Country)));
        Assert.IsFalse(typeof(ISanitizedAddress).IsPropertyNullable(nameof(ISanitizedAddress.Formatted)));
    }
}