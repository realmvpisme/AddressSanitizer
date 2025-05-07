using System.Security.Cryptography.X509Certificates;
using CompMagic.AddressSanitizer.Extensions.BidirectionalEnumerator;
using System.Text.RegularExpressions;
using CompMagic.AddressSanitizer.Components;
using CompMagic.AddressSanitizer.Tests.TestHelpers;

namespace CompMagic.AddressSanitizer.Tests;

[TestClass]
public class BidirectionalEnumeratorTests
{
    private IEnumerable<string?> _colorEnumerable = [];
    private IEnumerable<BidirectionalColorTest> _colorEnumerable2 = [];
    private IEnumerable<AddressComponent<string>> _addressEnumerable = [];

    [TestInitialize]
    public void Initialize()
    {
        _colorEnumerable = new List<string?> { "RED", "BLUE", "YELLOW", "ORANGE", "GREEN", "INDIGO" };

        _colorEnumerable2 = new List<BidirectionalColorTest>
        {
            new BidirectionalColorTest { Color = "RED" },
            new BidirectionalColorTest { Color = "BLUE" },
            new BidirectionalColorTest { Color = "YELLOW" },
            new BidirectionalColorTest { Color = "ORANGE" },
            new BidirectionalColorTest { Color = "GREEN" },
            new BidirectionalColorTest { Color = "INDIGO" }
        };

        var addressComponents = new AddressComponentCollection();
        addressComponents.AddComponent("2539")
            .AddComponent("WHITE")
            .AddComponent("BIRCH")
            .AddComponent("LANE")
            .AddComponent("3RD FLR LAUNDRY")
            .AddComponent("JOLIET")
            .AddComponent("ILLINOIS")
            .AddComponent("60435")
            .AddComponent("UNITED STATE OF AMERICA");
        _addressEnumerable = addressComponents.Components;
    }

    [TestMethod]
    public void InstantiateBidirectionalEnumerator_Success()
    {
        var enumerator = _colorEnumerable.GetBidirectionalEnumerator();

        Assert.IsNotNull(enumerator);
        Assert.IsNull(enumerator.Current);
        Assert.IsNull(enumerator.CurrentIndex);
    }

    [TestMethod]
    public void MoveNext_1_Success()
    {
        var enumerator = _colorEnumerable.GetBidirectionalEnumerator();
        enumerator.MoveNext();
        Assert.IsNotNull(enumerator);
        Assert.IsTrue(enumerator.Current == "RED");
        Assert.IsTrue(enumerator.CurrentIndex == 0);
    }

    [TestMethod]
    public void MoveNext_4_Success()
    {
        var enumerator = _colorEnumerable.GetBidirectionalEnumerator();
        enumerator.MoveNext();
        enumerator.MoveNext();
        enumerator.MoveNext();
        enumerator.MoveNext();


        Assert.IsNotNull(enumerator);
        Assert.IsTrue(enumerator.Current == "ORANGE");
        Assert.IsTrue(enumerator.CurrentIndex == 3);
    }

    [TestMethod]
    public void MovePrevious_Failed_BeginningOfCollection()
    {
        var enumerator = _colorEnumerable.GetBidirectionalEnumerator();
        Assert.IsFalse(enumerator.MovePrevious());
        Assert.IsNull(enumerator.CurrentIndex);
        Assert.IsNull(enumerator.Current);
    }

    [TestMethod]
    public void MoveNext_Failed_EndOfCollection()
    {
        var enumerator = _colorEnumerable.GetBidirectionalEnumerator();
        enumerator.MoveNext();
        enumerator.MoveNext();
        enumerator.MoveNext();
        enumerator.MoveNext();
        enumerator.MoveNext();

        Assert.IsTrue(enumerator.MoveNext());
        Assert.IsFalse(enumerator.MoveNext());
        Assert.IsNull(enumerator.Current);
        Assert.IsNull(enumerator.CurrentIndex);
    }

    [TestMethod]
    public void FindNext_Success()
    {
        var enumerator = _colorEnumerable.GetBidirectionalEnumerator();
        Assert.IsTrue(enumerator.FindNext("GREEN"));
        Assert.IsTrue(enumerator.Current == "GREEN");
        Assert.IsTrue(enumerator.CurrentIndex == 4);


        enumerator.Reset();
        Assert.IsTrue(enumerator.MoveNext());
        Assert.IsTrue(enumerator.FindNext("YELLOW"));
        Assert.IsTrue(enumerator.Current == "YELLOW");
        Assert.IsTrue(enumerator.CurrentIndex == 2);
    }

    [TestMethod]
    public void FindNext_Failed_NoSuchElement()
    {
        var enumerator = _colorEnumerable.GetBidirectionalEnumerator();
        Assert.IsFalse(enumerator.FindNext("VIOLET"));
        Assert.IsNull(enumerator.CurrentIndex);
        Assert.IsNull(enumerator.Current);
    }

    [TestMethod]
    public void FindNext_Failed_NoSuchNextElement()
    {
        var enumerator = _colorEnumerable.GetBidirectionalEnumerator();
        Assert.IsTrue(enumerator.MoveNext());
        Assert.IsTrue(enumerator.MoveNext());


        Assert.IsFalse(enumerator.FindPrevious("BLUE"));
        Assert.IsNull(enumerator.CurrentIndex);
        Assert.IsNull(enumerator.Current);
    }

    [TestMethod]
    public void FindNext_Failed_EndOfCollection()
    {
        var enumerator = _colorEnumerable.GetBidirectionalEnumerator();
        Assert.IsTrue(enumerator.FindNext("YELLOW"));
        Assert.IsTrue(enumerator.MoveNext());

        Assert.IsTrue(enumerator.FindNext("GREEN"));
        Assert.IsTrue(enumerator.MoveNext());
        Assert.IsFalse(enumerator.MoveNext());
        Assert.IsFalse(enumerator.FindNext("RED"));
    }

    [TestMethod]
    public void FindPrevious_Success()
    {
        var enumerator = _colorEnumerable.GetBidirectionalEnumerator();
        Assert.IsTrue(enumerator.MoveNext());
        Assert.IsTrue(enumerator.MoveNext());
        Assert.IsTrue(enumerator.MoveNext());
        Assert.IsTrue(enumerator.MoveNext());
        Assert.IsTrue(enumerator.MoveNext());


        Assert.IsTrue(enumerator.FindPrevious("YELLOW"));
        Assert.IsTrue(enumerator.CurrentIndex == 2);
        Assert.IsTrue(enumerator.Current == "YELLOW");

    }

    [TestMethod]
    public void FindPrevious_Failed_NoSuchElement()
    {
        var enumerator = _colorEnumerable.GetBidirectionalEnumerator();
        Assert.IsTrue(enumerator.MoveNext());
        Assert.IsTrue(enumerator.MoveNext());
        Assert.IsTrue(enumerator.MoveNext());

        Assert.IsFalse(enumerator.FindPrevious("GOLD"));
        Assert.IsNull(enumerator.CurrentIndex);
        Assert.IsNull(enumerator.Current);
    }

    [TestMethod]
    public void FindPrevious_Failed_NoSuchPreviousElement()
    {
        var enumerator = _colorEnumerable.GetBidirectionalEnumerator();
        Assert.IsTrue(enumerator.MoveNext());
        Assert.IsTrue(enumerator.MoveNext());
        Assert.IsTrue(enumerator.MoveNext());
        Assert.IsTrue(enumerator.MoveNext());
        Assert.IsTrue(enumerator.MoveNext());

        Assert.IsFalse(enumerator.FindPrevious("GREEN"));
        Assert.IsNull(enumerator.CurrentIndex);
        Assert.IsNull(enumerator.Current);
    }

    [TestMethod]
    public void FindPrevious_Failed_BeginningOfCollection()
    {
        var enumerator = _colorEnumerable.GetBidirectionalEnumerator();
        Assert.IsFalse(enumerator.FindPrevious("RED"));
        Assert.IsNull(enumerator.CurrentIndex);
        Assert.IsNull(enumerator.CurrentIndex);


        Assert.IsTrue(enumerator.MoveNext());
        Assert.IsTrue(enumerator.MoveNext());
        Assert.IsTrue(enumerator.FindPrevious("RED"));
        Assert.IsFalse(enumerator.MovePrevious());
        Assert.IsFalse(enumerator.FindPrevious("RED"));
    }

    [TestMethod]
    public void FindNext_Object_Success()
    {
        var enumerator = _colorEnumerable2.GetBidirectionalEnumerator();

        Assert.IsTrue(enumerator.FindNext(x => x.Color, "RED"));
        Assert.IsTrue(enumerator.Current.Color.Equals("RED"));
        Assert.IsTrue(enumerator.CurrentIndex == 0);
    }

    [TestMethod]
    public void FindPrevious_Object_Success()
    {
        var enumerator = _colorEnumerable2.GetBidirectionalEnumerator();

        Assert.IsTrue(enumerator.MoveNext());
        Assert.IsTrue(enumerator.MoveNext());
        Assert.IsTrue(enumerator.MoveNext());

        Assert.IsTrue(enumerator.FindPrevious(x => x.Color, "BLUE"));

        Assert.IsTrue(enumerator.Current.Color.Equals("BLUE"));
        Assert.IsTrue(enumerator.CurrentIndex == 1);
    }

    [TestMethod]
    public void FindNext_EnumerableContainsNullObject_Success()
    {
        _colorEnumerable = _colorEnumerable.Append(null);
        var enumerator = _colorEnumerable.GetBidirectionalEnumerator();

        Assert.IsTrue(enumerator.FindNext("INDIGO"));
        Assert.IsTrue(enumerator.MoveNext());
        Assert.IsFalse(enumerator.MoveNext());
    }


    [TestMethod]
    public void FindNext_RegularExpression_Floor_1_Success()
    {
        var enumerator = _addressEnumerable.GetBidirectionalEnumerator();

        Assert.IsTrue(enumerator.FindNext(x => x.Value, new Regex("3RD")));
        Assert.AreEqual(enumerator.Current?.Value, "3RD");
        Assert.AreEqual(enumerator.CurrentIndex, 4);
    }

    [TestMethod]
    public void FindNext_RegularExpression_Floor_2_Success()
    {
        var enumerator = _addressEnumerable.GetBidirectionalEnumerator();

        Assert.IsTrue(enumerator.FindNext(x => x.Value, new Regex("\\d[A-Z]+")));
        Assert.AreEqual(enumerator.Current?.Value, "3RD");
        Assert.AreEqual(enumerator.CurrentIndex, 4);
    }

    [TestMethod]
    public void FindNext_FunctionExpression_1_Success()
    {
        var enumerator = _colorEnumerable2.GetBidirectionalEnumerator();

        Assert.IsTrue(enumerator.FindNext(x => x.Color.Equals("RED")));
        Assert.IsTrue(enumerator.Current.Color == "RED");
    }

    [TestMethod]
    public void FindNext_FunctionExpression_Failed_EndOfCollection()
    {
        var enumerator = _colorEnumerable2.GetBidirectionalEnumerator();
        Assert.IsTrue(enumerator.FindNext(x => x.Color.Equals("INDIGO")));
        Assert.IsFalse(enumerator.FindNext(x => x.Color.Equals("RED")));
        Assert.IsNull(enumerator.CurrentIndex);
        Assert.IsNull(enumerator.Current);
        Assert.IsTrue(enumerator.AtCollectionEnd);
    }

    [TestMethod]
    public void FindPrevious_FunctionExpression_1_Success()
    {
        var enumerator = _colorEnumerable2.GetBidirectionalEnumerator();
        Assert.IsTrue(enumerator.MoveNext());
        Assert.IsTrue(enumerator.MoveNext());
        Assert.IsTrue(enumerator.MoveNext());
        Assert.IsTrue(enumerator.MoveNext());
        Assert.IsTrue(enumerator.MoveNext());
        Assert.IsTrue(enumerator.FindPrevious(x => x.Color.Equals("YELLOW")));
    }

    [TestMethod]
    public void FindPrevious_FunctionExpression_Failed_BeginningOfCollection()
    {
        var enumerator = _colorEnumerable2.GetBidirectionalEnumerator();
        Assert.IsTrue(enumerator.MoveNext());
        Assert.IsTrue(enumerator.MoveNext());
        Assert.IsTrue(enumerator.MoveNext());
        Assert.IsTrue(enumerator.MoveNext());
        Assert.IsTrue(enumerator.MoveNext());
        Assert.IsTrue(enumerator.FindPrevious(x => x.Color.Equals("YELLOW")));
        Assert.IsFalse(enumerator.FindPrevious(x => x.Color.Equals("INDIGO")));
        Assert.IsNull(enumerator.CurrentIndex);
        Assert.IsNull(enumerator.Current);
        Assert.IsTrue(enumerator.AtCollectionStart);
    }
}

internal class BidirectionalColorTest
{
    public required string Color { get; set; }
}