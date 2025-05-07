using CompMagic.AddressSanitizer.Components;
using CompMagic.AddressSanitizer.Enums;
using CompMagic.AddressSanitizer.Tests.TestHelpers.EqualityComparers;

namespace CompMagic.AddressSanitizer.Tests;

[TestClass]
public sealed class AddressSanitizerTests
{
    private Dictionary<int, SanitizableAddress> _testAddresses = new();
       private AddressSanitizer _addressSanitizer = new();

    [TestInitialize]
    public void Initialize()
    {
        _testAddresses.Add(1, new SanitizableAddress
        {
            HouseNumber = "2594 B",
            Street = "Old Bergman Rd.",
            City = "Harrison",
            State = "ar",
            ZipCode = "72601",
            Country = "us"
        });

        _testAddresses.Add(2, new SanitizableAddress
        {
            HouseNumber = "2359",
            Street = "White Birch Lane",
            Unit = "3rd Flr Laundry",
            City = "Joliet",
            State = "IL",
            ZipCode = "60435",
            Country = "Us"
        });

        _testAddresses.Add(3, new SanitizableAddress
        {
            HouseNumber = "451",
            Street = "Mt Silcox Dr",
            Building = "Apt A - 1st flr west",
            Unit = "Bldg 2, Apt A",
            City = "Thompson Falls",
            State = "MT",
            ZipCode = "59873",
            Country = "uS"
        });

        _testAddresses.Add(4, new SanitizableAddress
        {
            HouseNumber = "200",
            Street = "Saint Paul Place",
            Unit = "Flr:21 Suite 2222",
            City = "Baltimore",
            State = "MD",
            ZipCode = "21202",
            Country = "US"
        });

        _testAddresses.Add(5, new SanitizableAddress
        {
            Street = "HC 33 Box 39",
            City = "Compton",
            State = "Arkansas",
            ZipCode = "72624",
            Country = "US"
        });

        _testAddresses.Add(6, new SanitizableAddress
        {
            HouseNumber = "13925",
            Street = "South School Street",
            Unit = "1st Fl ",
            City = "Riverdale",
            State = "il",
            ZipCode = "60406",
            Country = "us"
        });

        _testAddresses.Add(7, new SanitizableAddress
        {
            HouseNumber = "56",
            Street = "Greenbrier Street",
            Unit = "2-105",
            City = "Marco Island",
            State= "FL",
            ZipCode = "34145",
            Country = "us"
        });

        _testAddresses.Add(8, new SanitizableAddress
        {
            HouseNumber = "835&",
            StreetDirectionPrefix = "s",
            Street = "Orange Street,",
            City = "Montura Ranches",
            State = "florida",
            ZipCode = "33440",
            Country = "us"
        });

        _testAddresses.Add(9, new SanitizableAddress
        {
            HouseNumber = "835 & 845",
            StreetDirectionPrefix = "s",
            Street = "Orange Street,",
            City = "Montura Ranches",
            State = "florida",
            ZipCode = "33440",
            Country = "us"
        });

        _testAddresses.Add(10, new SanitizableAddress
        {
            HouseNumber = "17",
            Street = "A Avenue",
            Floor = "flr 2",
            Unit = "Apt b",
            StreetDirectionSuffix = "south",
            City = "Harlowton",
            State = "mt",
            ZipCode = "59036",
            Country = "us"
        });

        _testAddresses.Add(11, new SanitizableAddress
        {
            HouseNumber = "312 1/2",
            Street = "E Haliburton Ave",
            City = "De Witt",
            State = "ar",
            ZipCode = "72042",
            Country = "us"
        });

        _testAddresses.Add(12, new SanitizableAddress
        {
            Street = "1023 South East 11th Street",
            City = "Cape Coral",
            State = "florida",
            ZipCode = "33990-1234",
            Country = " united states of america"
        });

        _testAddresses.Add(13, new SanitizableAddress
        {
            Street = "116 1/2 S Broadway St",
            City = "siloam springs",
            State = "arkansas",
            ZipCode = "72761",
            Country= "us"
        });

        _testAddresses.Add(14, new SanitizableAddress
        {
            HouseNumber = "7",
            Street = "D AND J ROAD",
            Building = "B",
            City = "Stuttgart",
            State = "arkansas",
            ZipCode = "72160",
            Country = "us"
        });

        //This is from an actual scenario encountered with GeoApify on 5/5/25.
        _testAddresses.Add(15, new SanitizableAddress
        {
            HouseNumber = "39",
            Street = "Quantock Hills Drive",
            Unit = "Bella Vista, AR 72715, United States of America",
            City = "Bella Vista",
            State = "Arkansas",
            ZipCode = "72715",
            Country = "us"
        });
    }

    #region Sanitize Success Tests

    [TestMethod]
    public void SanitizeAddresses_Success_1()
    {
        
        var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(1)!, out SanitizedAddress? sanitizedAddress);
        
        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "2594 B",
            Street = "OLD BERGMAN",
            StreetSuffix = "ROAD",
            City = "HARRISON",
            StateCode =  State.AR,
            State = "ARKANSAS",
            ZipCode = 72601,
            CountryCode = Country.US,
            Country = "UNITED STATES OF AMERICA",
            Formatted = "2594 B OLD BERGMAN ROAD, HARRISON, ARKANSAS 72601, UNITED STATES OF AMERICA"
        };
        
        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
        Assert.AreEqual(sanitizedAddress.ToApiQueryString(), "2594+B+OLD+BERGMAN+ROAD+HARRISON+ARKANSAS+72601");
        Assert.AreEqual(new List<string>{"2594", "B", "OLD", "BERGMAN", "ROAD", "HARRISON", "ARKANSAS", "72601"}.ToArray(), sanitizedAddress.ToStringArray(), new StringArrayEqualityComparer());

    }

    [TestMethod]
    public void SanitizeAddresses_Success_2()
    {
        var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(2)!, out SanitizedAddress? sanitizedAddress);
        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "2359",
            Street = "WHITE BIRCH",
            StreetSuffix = "LANE",
            Floor = 3,
            Unit = "LAUNDRY",
            City = "JOLIET",
            StateCode = State.IL,
            State = "ILLINOIS",
            ZipCode = 60435,
            CountryCode = Country.US,
            Formatted = "2359 WHITE BIRCH LANE, FLOOR 3, LAUNDRY, JOLIET, ILLINOIS 60435, UNITED STATES OF AMERICA",
            Country = "UNITED STATES OF AMERICA"
        };
        
        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
        Assert.AreEqual(sanitizedAddress.ToApiQueryString(), "2359+WHITE+BIRCH+LANE+FLOOR+3+LAUNDRY+JOLIET+ILLINOIS+60435");
        Assert.AreEqual(new List<string>{"2359", "WHITE", "BIRCH", "LANE", "FLOOR", "3", "LAUNDRY", "JOLIET", "ILLINOIS", "60435"}.ToArray(), sanitizedAddress.ToStringArray(), new StringArrayEqualityComparer());
    }

    [TestMethod]
    public void SanitizeAddresses_Success_3()
    {
        var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(3)!, out SanitizedAddress? sanitizedAddress);
        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "451",
            Street = "MOUNT SILCOX",
            StreetSuffix = "DRIVE",
            Building = "2",
            Floor = 1,
            Unit = "APT A",
            City = "THOMPSON FALLS",
            State = "MONTANA",
            StateCode = State.MT,
            ZipCode = 59873,
            CountryCode = Country.US,
            Country = "UNITED STATES OF AMERICA",
            Formatted = "451 MOUNT SILCOX DRIVE, BUILDING 2, FLOOR 1, APT A, THOMPSON FALLS, MONTANA 59873, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
        Assert.AreEqual("451+MOUNT+SILCOX+DRIVE+BUILDING+2+FLOOR+1+APT+A+THOMPSON+FALLS+MONTANA+59873", sanitizedAddress.ToApiQueryString());
        Assert.AreEqual(new List<string> { "451", "MOUNT", "SILCOX", "DRIVE", "BUILDING", "2", "FLOOR", "1", "APT", "A", "THOMPSON", "FALLS", "MONTANA", "59873" }.ToArray(), sanitizedAddress.ToStringArray(), new StringArrayEqualityComparer());
    }

    [TestMethod]
    public void SanitizeAddresses_Success_4()
    {
        var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(4)!, out SanitizedAddress? sanitizedAddress);
        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "200",
            Street = "SAINT PAUL",
            StreetSuffix = "PLACE",
            Floor = 21,
            Unit =  "SUITE 2222",
            City = "BALTIMORE",
            State = "MARYLAND",
            StateCode = State.MD,
            ZipCode = 21202,
            CountryCode = Country.US,
            Country = "UNITED STATES OF AMERICA",
            Formatted = "200 SAINT PAUL PLACE, FLOOR 21, SUITE 2222, BALTIMORE, MARYLAND 21202, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
        Assert.AreEqual("200+SAINT+PAUL+PLACE+FLOOR+21+SUITE+2222+BALTIMORE+MARYLAND+21202", sanitizedAddress.ToApiQueryString());

        Assert.AreEqual(new List<string> {"200", "SAINT", "PAUL", "PLACE", "FLOOR", "21", "SUITE", "2222", "BALTIMORE", "MARYLAND", "21202"}.ToArray(), sanitizedAddress.ToStringArray(), new StringArrayEqualityComparer());
    }

    [TestMethod]
    public void SanitizeAddress_Success_5()
    {
        var testAddress = _testAddresses.GetValueOrDefault(5);
        var results = _addressSanitizer.TrySanitize(testAddress!.Street, testAddress.City, testAddress.State, testAddress.ZipCode, testAddress.Country, out SanitizedAddress? sanitizedAddress);

        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "BOX 39",
            Street = "HC 33",
            City = "COMPTON",
            StateCode = State.AR,
            State = "ARKANSAS",
            ZipCode = 72624,
            CountryCode = Country.US,
            Country = "UNITED STATES OF AMERICA",
            Formatted = "BOX 39 HC 33, COMPTON, ARKANSAS 72624, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
        Assert.AreEqual("BOX+39+HC+33+COMPTON+ARKANSAS+72624", sanitizedAddress.ToApiQueryString());
        Assert.AreEqual(new List<string> {"BOX", "39", "HC", "33", "COMPTON", "ARKANSAS", "72624"}.ToArray(), sanitizedAddress.ToStringArray(), new StringArrayEqualityComparer());
    }

    [TestMethod]
    public void SanitizeAddress_Success_6()
    {
        var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(6)!, out SanitizedAddress? sanitizedAddress);
        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "13925",
            StreetDirectionPrefix = StreetDirection.S,
            Street = "SCHOOL",
            StreetSuffix = "STREET",
            Floor = 1,
            City = "RIVERDALE",
            StateCode = State.IL,
            State = "ILLINOIS",
            ZipCode = 60406,
            CountryCode = Country.US,
            Country = "UNITED STATES OF AMERICA",
            Formatted = "13925 SOUTH SCHOOL STREET, FLOOR 1, RIVERDALE, ILLINOIS 60406, UNITED STATES OF AMERICA"

        };
        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
        Assert.AreEqual("13925+SOUTH+SCHOOL+STREET+FLOOR+1+RIVERDALE+ILLINOIS+60406", sanitizedAddress.ToApiQueryString());

    }

    [TestMethod]
    public void SanitizeAddress_Success_6_StringifiedStreetAddress()
    {
        var results = _addressSanitizer.TrySanitize("13925 South School STreet", "Riverdale", "Illinois", "60406", "us", out SanitizedAddress? sanitizedAddress);
        
        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "13925",
            StreetDirectionPrefix = StreetDirection.S,
            Street = "SCHOOL",
            StreetSuffix = "STREET",
            City = "RIVERDALE",
            StateCode = State.IL,
            State = "ILLINOIS",
            ZipCode = 60406,
            CountryCode = Country.US,
            Country = "UNITED STATES OF AMERICA",
            Formatted = "13925 SOUTH SCHOOL STREET, RIVERDALE, ILLINOIS 60406, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
    }

    [TestMethod]
    public void SanitizeAddress_Success_7()
    {
        var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(7)!, out SanitizedAddress? sanitizedAddress);
        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "56",
            Street = "GREENBRIER",
            StreetSuffix = "STREET",
            Unit = "2-105",
            City = "MARCO ISLAND",
            StateCode = State.FL,
            State = "FLORIDA",
            ZipCode = 34145,
            CountryCode = Country.US,
            Country = "UNITED STATES OF AMERICA",
            Formatted = "56 GREENBRIER STREET, 2-105, MARCO ISLAND, FLORIDA 34145, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
        Assert.AreEqual("56+GREENBRIER+STREET+2-105+MARCO+ISLAND+FLORIDA+34145", sanitizedAddress.ToApiQueryString());
    }

    [TestMethod]
    public void SanitizeAddress_Success_8()
    {
        var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(8)!, out SanitizedAddress? sanitizedAddress);
        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "835",
            StreetDirectionPrefix = StreetDirection.S,
            Street = "ORANGE",
            StreetSuffix = "STREET",
            City = "MONTURA RANCHES",
            StateCode = State.FL,
            State = "FLORIDA",
            ZipCode = 33440,
            CountryCode = Country.US,
            Country = "UNITED STATES OF AMERICA",
            Formatted = "835 SOUTH ORANGE STREET, MONTURA RANCHES, FLORIDA 33440, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
        Assert.AreEqual("835+SOUTH+ORANGE+STREET+MONTURA+RANCHES+FLORIDA+33440", sanitizedAddress.ToApiQueryString());
    }


    [TestMethod]
    public void SanitizeAddress_Success_10()
    {
        var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(10)!, out SanitizedAddress? sanitizedAddress);
        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "17",
            Street = "A",
            StreetSuffix = "AVENUE",
            StreetDirectionSuffix = StreetDirection.S,
            Floor = 2,
            Unit = "APT B",
            City = "HARLOWTON",
            StateCode = State.MT,
            State = "MONTANA",
            ZipCode = 59036,
            CountryCode = Country.US,
            Country = "UNITED STATES OF AMERICA",
            Formatted = "17 A AVENUE SOUTH, FLOOR 2, APT B, HARLOWTON, MONTANA 59036, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
        Assert.AreEqual("17+A+AVENUE+SOUTH+FLOOR+2+APT+B+HARLOWTON+MONTANA+59036", sanitizedAddress.ToApiQueryString());
    }

    [TestMethod]
    public void SanitizeAddress_Success_11()
    {
        var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(11)!, out SanitizedAddress? sanitizedAddress);
        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "312 1/2",
            StreetDirectionPrefix = StreetDirection.E,
            Street = "HALIBURTON",
            StreetSuffix = "AVENUE",
            City = "DE WITT",
            StateCode = State.AR,
            State = "ARKANSAS",
            ZipCode = 72042,
            CountryCode = Country.US,
            Country = "UNITED STATES OF AMERICA",
            Formatted = "312 1/2 EAST HALIBURTON AVENUE, DE WITT, ARKANSAS 72042, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
        Assert.AreEqual("312+1/2+EAST+HALIBURTON+AVENUE+DE+WITT+ARKANSAS+72042", sanitizedAddress.ToApiQueryString());
    }


[TestMethod]
public void SanitizeAddress_Success_12()
{
    var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(12)!, out SanitizedAddress? sanitizedAddress);
    var expectedAddress = new SanitizedAddress
    {
        HouseNumber = "1023",
        StreetDirectionPrefix = StreetDirection.SE,
        Street = "11TH",
        StreetSuffix = "STREET",
        City = "CAPE CORAL",
        StateCode = State.FL,
        State = "FLORIDA",
        ZipCode = 33990,
        CountryCode = Country.US,
        Country = "UNITED STATES OF AMERICA",
        Formatted = "1023 SOUTHEAST 11TH STREET, CAPE CORAL, FLORIDA 33990, UNITED STATES OF AMERICA"
    };

    Assert.IsTrue(results.Success);
    Assert.IsNull(results.ErrorMessage);
    Assert.IsNotNull(sanitizedAddress);
    Assert.AreEqual(expectedAddress, sanitizedAddress);
    Assert.AreEqual("1023+SOUTHEAST+11TH+STREET+CAPE+CORAL+FLORIDA+33990", sanitizedAddress.ToApiQueryString());
}

[TestMethod]
public void SanitizeAddress_Success_13()
{
    var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(13)!, out SanitizedAddress? sanitizedAddress);
    var expectedAddress = new SanitizedAddress
    {
        HouseNumber = "116 1/2",
        StreetDirectionPrefix = StreetDirection.S,
        Street = "BROADWAY",
        StreetSuffix = "STREET",
        City = "SILOAM SPRINGS",
        StateCode = State.AR,
        State = "ARKANSAS",
        ZipCode = 72761,
        CountryCode = Country.US,
        Country = "UNITED STATES OF AMERICA",
        Formatted = "116 1/2 SOUTH BROADWAY STREET, SILOAM SPRINGS, ARKANSAS 72761, UNITED STATES OF AMERICA"
    };

    Assert.IsTrue(results.Success);
    Assert.IsNull(results.ErrorMessage);
    Assert.IsNotNull(sanitizedAddress);
    Assert.AreEqual(expectedAddress, sanitizedAddress);
    Assert.AreEqual("116+1/2+SOUTH+BROADWAY+STREET+SILOAM+SPRINGS+ARKANSAS+72761", sanitizedAddress.ToApiQueryString());
}

[TestMethod]
public void SanitizeAddress_Success_14()
{
    var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(14)!, out SanitizedAddress? sanitizedAddress);
    var expectedAddress = new SanitizedAddress
    {
        HouseNumber = "7",
        Street = "D AND J",
        StreetSuffix = "ROAD",
        Building = "B",
        City = "STUTTGART",
        StateCode = State.AR,
        State = "ARKANSAS",
        ZipCode = 72160,
        CountryCode = Country.US,
        Country = "UNITED STATES OF AMERICA",
        Formatted = "7 D AND J ROAD, BUILDING B, STUTTGART, ARKANSAS 72160, UNITED STATES OF AMERICA"
    };

    Assert.IsTrue(results.Success);
    Assert.IsNull(results.ErrorMessage);
    Assert.IsNotNull(sanitizedAddress);
    Assert.AreEqual(expectedAddress, sanitizedAddress);
    Assert.AreEqual("7+D+AND+J+ROAD+BUILDING+B+STUTTGART+ARKANSAS+72160", sanitizedAddress.ToApiQueryString());
}

[TestMethod]
public void SanitizeAddress_Success_15()
{
    var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(15)!, out SanitizedAddress? sanitizedAddress);
    var expectedAddress = new SanitizedAddress
    {
        HouseNumber = "39",
        Street = "QUANTOCK HILLS",
        StreetSuffix = "DRIVE",
        City = "BELLA VISTA",
        StateCode = State.AR,
        State = "ARKANSAS",
        ZipCode = 72715,
        CountryCode = Country.US,
        Country = "UNITED STATES OF AMERICA",
        Formatted = "39 QUANTOCK HILLS DRIVE, BELLA VISTA, ARKANSAS 72715, UNITED STATES OF AMERICA"
    };

    Assert.IsTrue(results.Success);
    Assert.IsNull(results.ErrorMessage);
    Assert.IsNotNull(sanitizedAddress);
    Assert.AreEqual(expectedAddress, sanitizedAddress);
    Assert.AreEqual("39+QUANTOCK+HILLS+DRIVE+BELLA+VISTA+ARKANSAS+72715", sanitizedAddress.ToApiQueryString());
}

    #endregion


    #region Sanitize Failure Tests
    /*
    [TestMethod]
    public void SanitizeAddress_Failed_NullStreetAddress()
    {
        Assert.ThrowsException<AddressSanitizerException>(() =>
        {
            var addressSanitizer = new CompMagic.Utilities.AddressSanitizer.AddressSanitizer<SanitizableAddress, SanitizedAddress>(null, "Janesville", "Wisconsin", "53545", "US");
        });

        Assert.ThrowsException<AddressSanitizerException>(() =>
        {
            var addressSanitizer = new CompMagic.Utilities.AddressSanitizer.AddressSanitizer<SanitizableAddress, SanitizedAddress>("", "Janesville", "Wisconsin", "53545", "US");
        });

        Assert.ThrowsException<AddressSanitizerException>(() =>
        {
            var addressSanitizer = new CompMagic.Utilities.AddressSanitizer.AddressSanitizer<SanitizableAddress, SanitizedAddress>("  ", "Janesville", "Wisconsin", "53545", "US");
        });
    }


    [TestMethod]
    public void SanitizeAddress_Failed_NullCity()
    {
        Assert.ThrowsException<AddressSanitizerException>(() =>
        {
            var addressSanitizer = new CompMagic.Utilities.AddressSanitizer.AddressSanitizer<SanitizableAddress, SanitizedAddress>("927 Walker St.", string.Empty, "Wisconsin", "53545", "US");
        });

        Assert.ThrowsException<AddressSanitizerException>(() =>
        {
            var addressSanitizer = new CompMagic.Utilities.AddressSanitizer.AddressSanitizer<SanitizableAddress, SanitizedAddress>("927 Walker St.", null, "Wisconsin", "53545", "US");
        });

        Assert.ThrowsException<AddressSanitizerException>(() =>
        {
            var addressSanitizer = new CompMagic.Utilities.AddressSanitizer.AddressSanitizer<SanitizableAddress, SanitizedAddress>("927 Walker St.", "    ", "Wisconsin", "53545", "US");
        });
    }


    [TestMethod]
    public void SanitizeAddress_Failed_NullState()
    {
        Assert.ThrowsException<AddressSanitizerException>(() =>
        {
            var addressSanitizer = new CompMagic.Utilities.AddressSanitizer.AddressSanitizer<SanitizableAddress, SanitizedAddress>("927 Walker St.", "Janesville", string.Empty, "53545", "US");
        });

        Assert.ThrowsException<AddressSanitizerException>(() =>
        {
            var addressSanitizer = new CompMagic.Utilities.AddressSanitizer.AddressSanitizer<SanitizableAddress, SanitizedAddress>("927 Walker St.", "Janesville", null, "53545", "US");
        });

        Assert.ThrowsException<AddressSanitizerException>(() =>
        {
            var addressSanitizer = new CompMagic.Utilities.AddressSanitizer.AddressSanitizer<SanitizableAddress, SanitizedAddress>("927 Walker St.", "Janesville", "   ", "53545", "US");
        });
    }

    [TestMethod]
    public void SanitizeAddress_Failed_InvalidZipcode()
    {
        Assert.ThrowsException<AddressSanitizerException>(() =>
        {
            var addressSanitizer = new CompMagic.Utilities.AddressSanitizer.AddressSanitizer<SanitizableAddress, SanitizedAddress>("927 Walker St.", "Janesville", "Wisconsin", string.Empty, "US");
        });

        Assert.ThrowsException<AddressSanitizerException>(() =>
        {
            var addressSanitizer = new CompMagic.Utilities.AddressSanitizer.AddressSanitizer<SanitizableAddress, SanitizedAddress>("927 Walker St.", "Janesville", "Wisconsin", null, "US");
        });

        Assert.ThrowsException<AddressSanitizerException>(() =>
        {
            var addressSanitizer = new CompMagic.Utilities.AddressSanitizer.AddressSanitizer<SanitizableAddress, SanitizedAddress>("927 Walker St.", "Janesville", "Wisconsin", " ", "US");
        });

        Assert.ThrowsException<AddressSanitizerException>(() =>
        {
            var addressSanitizer = new CompMagic.Utilities.AddressSanitizer.AddressSanitizer<SanitizableAddress, SanitizedAddress>("927 Walker St.", "Janesville", "Wisconsin", "5354", "US");
        });
    }

    [TestMethod]
    public void SanitizeAddress_Failed_InvalidCountryCode()
    {
        Assert.ThrowsException<AddressSanitizerException>(() =>
        {
            var addressSanitizer = new CompMagic.Utilities.AddressSanitizer.AddressSanitizer<SanitizableAddress, SanitizedAddress>("927 Walker St.", "Janesville", "Wisconsin", "53545", "");
        });

        Assert.ThrowsException<AddressSanitizerException>(() =>
        {
            var addressSanitizer = new CompMagic.Utilities.AddressSanitizer.AddressSanitizer<SanitizableAddress, SanitizedAddress>("927 Walker St.", "Janesville", "Wisconsin", "53545", null);
        });

        Assert.ThrowsException<AddressSanitizerException>(() =>
        {
            var addressSanitizer = new CompMagic.Utilities.AddressSanitizer.AddressSanitizer<SanitizableAddress, SanitizedAddress>("927 Walker St.", "Janesville", "Wisconsin", "53545", "  ");
        });

        Assert.ThrowsException<AddressSanitizerException>(() =>
        {
            var addressSanitizer = new CompMagic.Utilities.AddressSanitizer.AddressSanitizer<SanitizableAddress, SanitizedAddress>("927 Walker St.", "Janesville", "Wisconsin", "53545", "USA");
        });
    }

    [TestMethod]
    public void SanitizeAddress_Failed_MultipleHouseNumbers()
    {
        Assert.ThrowsException<AddressSanitizerException>(() =>
        {
            _ = new CompMagic.Utilities.AddressSanitizer.AddressSanitizer<SanitizableAddress, SanitizedAddress>(_testAddresses.GetValueOrDefault(9)!);
        });
    }
    */

#endregion

}