using CompMagic.AddressSanitizer.Components;
using CompMagic.AddressSanitizer.Enums;
using CompMagic.AddressSanitizer.EqualityComparers;
using CompMagic.AddressSanitizer.Tests.TestHelpers;

namespace CompMagic.AddressSanitizer.Tests;

[TestClass]
public sealed class AddressSanitizerTests
{
    private readonly AddressSanitizer _addressSanitizer =
        new(AddressSanitizerOptionsBuilder
            .InitializeWithDefaultSettings()
            .Build());
    private readonly Dictionary<int, SanitizableAddress> _testAddresses = new();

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
            State = "FL",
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
            Country = "us"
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

        _testAddresses.Add(16, new SanitizableAddress
        {
            HouseNumber = "2961",
            Street = "N Bluegrass Pl",
            StreetDirectionPrefix = "",
            StreetDirectionSuffix = "",
            City = "Fayetteville",
            State = "AR",
            ZipCode = "72704",
            Country = "us"
        });

        _testAddresses.Add(17, new SanitizableAddress
        {
            HouseNumber = "N10560",
            Street = "Water St",
            City = "lomira",
            State = "Wisconsin",
            ZipCode = "53048",
            Country = "us"
        });

        _testAddresses.Add(18, new SanitizableAddress
        {
            Street = "N10560 Water St",
            City = "lomira",
            State = "Wisconsin",
            ZipCode = "53048",
            Country = "us"
        });

        _testAddresses.Add(19, new SanitizableAddress
        {
            HouseNumber = "W266N2150",
            Street = "Cattail Court",
            City = "Pewaukee",
            State = "wi",
            ZipCode = "53072",
            Country = "US"
        });

        _testAddresses.Add(20, new SanitizableAddress
        {
            Street = "W266N2150 Cattail Court",
            City = "Pewaukee",
            State = "wi",
            ZipCode = "53072",
            Country = "US"
        });

        _testAddresses.Add(21, new SanitizableAddress
        {
            HouseNumber = "W6986",
            Street = "county road f",
            City = "mitchell",
            State = "Wi",
            ZipCode = "53011",
            Country = "us"
        });

        _testAddresses.Add(22, new SanitizableAddress
        {
            HouseNumber = "1830",
            Street = "E Avenue",
            City = "manteca",
            State = "CA",
            ZipCode = "95336",
            Country = "us"
        });

        _testAddresses.Add(23, new SanitizableAddress
        {
            HouseNumber = "436",
            Street = "N road",
            City = "Los Banos",
            State = "CA",
            ZipCode = "93635",
            Country = "us"
        });

        _testAddresses.Add(24, new SanitizableAddress
        {
            HouseNumber = "6624",
            Street = "South Drive",
            City = "Louisville",
            State = "ky",
            ZipCode = "40272",
            Country = "us"
        });

        _testAddresses.Add(25, new SanitizableAddress
        {
            HouseNumber = "1761",
            Street = "1761 Mahogany Circle",
            City = "Minden",
            State = "Nevada",
            ZipCode = "89423",
            Country = "us"
        });

        _testAddresses.Add(26, new SanitizableAddress
        {
            HouseNumber = "23",
            Street = "23rd Avenue",
            StreetDirectionSuffix = "west",
            City = "Pahrump",
            State = "Nevada",
            ZipCode = "12345",
            Country = "us"
        });

        _testAddresses.Add(27, new SanitizableAddress
        {
            HouseNumber = "23",
            Street = "23rd Avenue Unit 23",
            Unit = "UNIT 23",
            StreetDirectionSuffix = "west",
            City = "Pahrump",
            State = "Nevada",
            ZipCode = "12345",
            Country = "us"
        });
        _testAddresses.Add(28, new SanitizableAddress
        {
            HouseNumber = "308",
            Street = "Murphy Street",
            City = "Interlachen",
            State = "FL",
            ZipCode = "32148",
            Country = "us"
        });
        _testAddresses.Add(29, new SanitizableAddress
        {
            HouseNumber = "1702",
            Street = "Ocean Blvd N Ph 51",
            City = "Myrtle Beach",
            State = "SC",
            ZipCode = "29577",
            Country = "us"
        });
        _testAddresses.Add(30, new SanitizableAddress
        {
            HouseNumber = "24",
            Street = "Shadow Creek Court",
            City = "fairfax",
            State = "ca",
            ZipCode = "94930",
            Country = "us"
        });
        
        _testAddresses.Add(31, new SanitizableAddress
        {
            HouseNumber = "1707",
            Street = "mahogany way",
            Unit = "apt 63",
            City = "antioch",
            State = "ca",
            ZipCode = "94509",
            Country = "us"
        });
        
        _testAddresses.Add(32, new SanitizableAddress
        {
            HouseNumber = "73450",
            Street = "country club",
            Unit = "spc 345",
            City = "palm desert",
            State = "ca",
            ZipCode = "92260",
            Country = "us"
        });
    }

    #region Sanitize Success Tests

    [TestMethod]
    public void SanitizeAddresses_Success_1()
    {
        var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(1)!,
            out SanitizedAddress? sanitizedAddress);
        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "2594 B",
            Street = "OLD BERGMAN",
            StreetSuffix = "ROAD",
            City = "HARRISON",
            StateCode = State.AR,
            PostalCode = 72601.ToString(),
            CountryCode = Country.US,
            Formatted = "2594 B OLD BERGMAN ROAD, HARRISON, ARKANSAS 72601, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
        Assert.AreEqual("2594+B+OLD+BERGMAN+ROAD+HARRISON+ARKANSAS+72601+UNITED+STATES+OF+AMERICA",
            sanitizedAddress.ToApiQueryString());
        Assert.AreEqual(
            new List<string>
            {
                "2594", "B", "OLD", "BERGMAN", "ROAD", "HARRISON", "ARKANSAS", "72601", "UNITED", "STATES", "OF",
                "AMERICA"
            }.ToArray(), sanitizedAddress.ToStringArray(), new StringArrayEqualityComparer());
    }

    [TestMethod]
    public void SanitizeAddresses_Success_2()
    {
        var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(2)!,
            out SanitizedAddress? sanitizedAddress);
        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "2359",
            Street = "WHITE BIRCH",
            StreetSuffix = "LANE",
            Floor = 3,
            Unit = "LAUNDRY",
            City = "JOLIET",
            StateCode = State.IL,
            PostalCode = 60435.ToString(),
            CountryCode = Country.US,
            Formatted = "2359 WHITE BIRCH LANE, FLOOR 3, LAUNDRY, JOLIET, ILLINOIS 60435, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
        Assert.AreEqual(sanitizedAddress.ToApiQueryString(),
            "2359+WHITE+BIRCH+LANE+FLOOR+3+LAUNDRY+JOLIET+ILLINOIS+60435+UNITED+STATES+OF+AMERICA");
        Assert.AreEqual(
            new List<string>
            {
                "2359", "WHITE", "BIRCH", "LANE", "FLOOR", "3", "LAUNDRY", "JOLIET", "ILLINOIS", "60435", "UNITED",
                "STATES", "OF", "AMERICA"
            }.ToArray(), sanitizedAddress.ToStringArray(), new StringArrayEqualityComparer());
    }

    [TestMethod]
    public void SanitizeAddresses_Success_3()
    {
        var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(3)!,
            out SanitizedAddress? sanitizedAddress);
        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "451",
            Street = "MT SILCOX",
            StreetSuffix = "DRIVE",
            Building = "2",
            Floor = 1,
            Unit = "APT A",
            City = "THOMPSON FALLS",
            StateCode = State.MT,
            PostalCode = 59873.ToString(),
            CountryCode = Country.US,
            Formatted =
                "451 MT SILCOX DRIVE, BUILDING 2, FLOOR 1, APT A, THOMPSON FALLS, MONTANA 59873, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
        Assert.AreEqual(
            "451+MT+SILCOX+DRIVE+BUILDING+2+FLOOR+1+APT+A+THOMPSON+FALLS+MONTANA+59873+UNITED+STATES+OF+AMERICA",
            sanitizedAddress.ToApiQueryString());
        Assert.AreEqual(
            new List<string>
            {
                "451", "MT", "SILCOX", "DRIVE", "BUILDING", "2", "FLOOR", "1", "APT", "A", "THOMPSON", "FALLS",
                "MONTANA", "59873", "UNITED", "STATES", "OF", "AMERICA"
            }.ToArray(), sanitizedAddress.ToStringArray(), new StringArrayEqualityComparer());
    }

    [TestMethod]
    public void SanitizeAddresses_Success_4()
    {
        var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(4)!,
            out SanitizedAddress? sanitizedAddress);
        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "200",
            Street = "SAINT PAUL",
            StreetSuffix = "PLACE",
            Floor = 21,
            Unit = "SUITE 2222",
            City = "BALTIMORE",
            StateCode = State.MD,
            PostalCode = 21202.ToString(),
            CountryCode = Country.US,
            Formatted =
                "200 SAINT PAUL PLACE, FLOOR 21, SUITE 2222, BALTIMORE, MARYLAND 21202, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
        Assert.AreEqual("200+SAINT+PAUL+PLACE+FLOOR+21+SUITE+2222+BALTIMORE+MARYLAND+21202+UNITED+STATES+OF+AMERICA",
            sanitizedAddress.ToApiQueryString());

        Assert.AreEqual(
            new List<string>
            {
                "200", "SAINT", "PAUL", "PLACE", "FLOOR", "21", "SUITE", "2222", "BALTIMORE", "MARYLAND", "21202",
                "UNITED", "STATES", "OF", "AMERICA"
            }.ToArray(), sanitizedAddress.ToStringArray(), new StringArrayEqualityComparer());
    }

    [TestMethod]
    public void SanitizeAddress_Success_5()
    {
        var testAddress = _testAddresses.GetValueOrDefault(5);
        var results = _addressSanitizer.TrySanitize(testAddress!.Street, testAddress.City, testAddress.State,
            testAddress.ZipCode, testAddress.Country, out SanitizedAddress? sanitizedAddress);

        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "BOX 39",
            Street = "HC 33",
            City = "COMPTON",
            StateCode = State.AR,
            PostalCode = 72624.ToString(),
            CountryCode = Country.US,
            Formatted = "BOX 39 HC 33, COMPTON, ARKANSAS 72624, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
        Assert.AreEqual("BOX+39+HC+33+COMPTON+ARKANSAS+72624+UNITED+STATES+OF+AMERICA",
            sanitizedAddress.ToApiQueryString());
        Assert.AreEqual(
            new List<string>
                    { "BOX", "39", "HC", "33", "COMPTON", "ARKANSAS", "72624", "UNITED", "STATES", "OF", "AMERICA" }
                .ToArray(), sanitizedAddress.ToStringArray(), new StringArrayEqualityComparer());
    }

    [TestMethod]
    public void SanitizeAddress_Success_6()
    {
        var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(6)!,
            out SanitizedAddress? sanitizedAddress);
        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "13925",
            StreetDirectionPrefix = Direction.S,
            Street = "SCHOOL",
            StreetSuffix = "STREET",
            Floor = 1,
            City = "RIVERDALE",
            StateCode = State.IL,
            PostalCode = 60406.ToString(),
            CountryCode = Country.US,
            Formatted = "13925 SOUTH SCHOOL STREET, FLOOR 1, RIVERDALE, ILLINOIS 60406, UNITED STATES OF AMERICA"
        };
        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
        Assert.AreEqual("13925+SOUTH+SCHOOL+STREET+FLOOR+1+RIVERDALE+ILLINOIS+60406+UNITED+STATES+OF+AMERICA",
            sanitizedAddress.ToApiQueryString());
    }

    [TestMethod]
    public void SanitizeAddress_Success_6_StringifiedStreetAddress()
    {
        var results = _addressSanitizer.TrySanitize("13925 South School STreet", "Riverdale", "Illinois", "60406", "us",
            out SanitizedAddress? sanitizedAddress);

        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "13925",
            StreetDirectionPrefix = Direction.S,
            Street = "SCHOOL",
            StreetSuffix = "STREET",
            City = "RIVERDALE",
            StateCode = State.IL,
            PostalCode = 60406.ToString(),
            CountryCode = Country.US,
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
        var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(7)!,
            out SanitizedAddress? sanitizedAddress);
        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "56",
            Street = "GREENBRIER",
            StreetSuffix = "STREET",
            Unit = "2-105",
            City = "MARCO ISLAND",
            StateCode = State.FL,
            PostalCode = 34145.ToString(),
            CountryCode = Country.US,
            Formatted = "56 GREENBRIER STREET, 2-105, MARCO ISLAND, FLORIDA 34145, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
        Assert.AreEqual("56+GREENBRIER+STREET+2-105+MARCO+ISLAND+FLORIDA+34145+UNITED+STATES+OF+AMERICA",
            sanitizedAddress.ToApiQueryString());
    }

    [TestMethod]
    public void SanitizeAddress_Success_8()
    {
        var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(8)!,
            out SanitizedAddress? sanitizedAddress);
        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "835",
            StreetDirectionPrefix = Direction.S,
            Street = "ORANGE",
            StreetSuffix = "STREET",
            City = "MONTURA RANCHES",
            StateCode = State.FL,
            PostalCode = 33440.ToString(),
            CountryCode = Country.US,
            Formatted = "835 SOUTH ORANGE STREET, MONTURA RANCHES, FLORIDA 33440, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
        Assert.AreEqual("835+SOUTH+ORANGE+STREET+MONTURA+RANCHES+FLORIDA+33440+UNITED+STATES+OF+AMERICA",
            sanitizedAddress.ToApiQueryString());
    }


    [TestMethod]
    public void SanitizeAddress_Success_10()
    {
        var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(10)!,
            out SanitizedAddress? sanitizedAddress);
        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "17",
            Street = "A",
            StreetSuffix = "AVENUE",
            StreetDirectionSuffix = Direction.S,
            Floor = 2,
            Unit = "APT B",
            City = "HARLOWTON",
            StateCode = State.MT,
            PostalCode = 59036.ToString(),
            CountryCode = Country.US,
            Formatted = "17 A AVENUE SOUTH, FLOOR 2, APT B, HARLOWTON, MONTANA 59036, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
        Assert.AreEqual("17+A+AVENUE+SOUTH+FLOOR+2+APT+B+HARLOWTON+MONTANA+59036+UNITED+STATES+OF+AMERICA",
            sanitizedAddress.ToApiQueryString());
    }

    [TestMethod]
    public void SanitizeAddress_Success_11()
    {
        var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(11)!,
            out SanitizedAddress? sanitizedAddress);
        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "312 1/2",
            StreetDirectionPrefix = Direction.E,
            Street = "HALIBURTON",
            StreetSuffix = "AVENUE",
            City = "DE WITT",
            StateCode = State.AR,
            PostalCode = 72042.ToString(),
            CountryCode = Country.US,
            Formatted = "312 1/2 EAST HALIBURTON AVENUE, DE WITT, ARKANSAS 72042, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
        Assert.AreEqual("312+1/2+EAST+HALIBURTON+AVENUE+DE+WITT+ARKANSAS+72042+UNITED+STATES+OF+AMERICA",
            sanitizedAddress.ToApiQueryString());
    }


    [TestMethod]
    public void SanitizeAddress_Success_12()
    {
        var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(12)!,
            out SanitizedAddress? sanitizedAddress);
        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "1023",
            StreetDirectionPrefix = Direction.SE,
            Street = "11TH",
            StreetSuffix = "STREET",
            City = "CAPE CORAL",
            StateCode = State.FL,
            PostalCode = "33990-1234",
            CountryCode = Country.US,
            Formatted = "1023 SOUTH EAST 11TH STREET, CAPE CORAL, FLORIDA 33990-1234, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
        Assert.AreEqual("1023+SOUTH+EAST+11TH+STREET+CAPE+CORAL+FLORIDA+33990-1234+UNITED+STATES+OF+AMERICA",
            sanitizedAddress.ToApiQueryString());
    }

    [TestMethod]
    public void SanitizeAddress_Success_13()
    {
        var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(13)!,
            out SanitizedAddress? sanitizedAddress);
        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "116 1/2",
            StreetDirectionPrefix = Direction.S,
            Street = "BROADWAY",
            StreetSuffix = "STREET",
            City = "SILOAM SPRINGS",
            StateCode = State.AR,
            PostalCode = 72761.ToString(),
            CountryCode = Country.US,
            Formatted = "116 1/2 SOUTH BROADWAY STREET, SILOAM SPRINGS, ARKANSAS 72761, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
        Assert.AreEqual("116+1/2+SOUTH+BROADWAY+STREET+SILOAM+SPRINGS+ARKANSAS+72761+UNITED+STATES+OF+AMERICA",
            sanitizedAddress.ToApiQueryString());
    }

    [TestMethod]
    public void SanitizeAddress_Success_14()
    {
        var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(14)!,
            out SanitizedAddress? sanitizedAddress);
        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "7",
            Street = "D AND J",
            StreetSuffix = "ROAD",
            Building = "B",
            City = "STUTTGART",
            StateCode = State.AR,
            PostalCode = 72160.ToString(),
            CountryCode = Country.US,
            Formatted = "7 D AND J ROAD, BUILDING B, STUTTGART, ARKANSAS 72160, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
        Assert.AreEqual("7+D+AND+J+ROAD+BUILDING+B+STUTTGART+ARKANSAS+72160+UNITED+STATES+OF+AMERICA",
            sanitizedAddress.ToApiQueryString());
    }

    [TestMethod]
    public void SanitizeAddress_Success_15()
    {
        var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(15)!,
            out SanitizedAddress? sanitizedAddress);
        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "39",
            Street = "QUANTOCK HILLS",
            StreetSuffix = "DRIVE",
            City = "BELLA VISTA",
            StateCode = State.AR,
            PostalCode = 72715.ToString(),
            CountryCode = Country.US,
            Formatted = "39 QUANTOCK HILLS DRIVE, BELLA VISTA, ARKANSAS 72715, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
        Assert.AreEqual("39+QUANTOCK+HILLS+DRIVE+BELLA+VISTA+ARKANSAS+72715+UNITED+STATES+OF+AMERICA",
            sanitizedAddress.ToApiQueryString());
    }

    [TestMethod]
    public void SanitizeAddress_Success_15_DerivedReturnType()
    {
        var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(15)!,
            out ValidatedAddress? sanitizedAddress);
        var expectedAddress = new ValidatedAddress
        {
            HouseNumber = "39",
            Street = "QUANTOCK HILLS",
            StreetSuffix = "DRIVE",
            City = "BELLA VISTA",
            StateCode = State.AR,
            PostalCode = 72715.ToString(),
            CountryCode = Country.US,
            Formatted = "39 QUANTOCK HILLS DRIVE, BELLA VISTA, ARKANSAS 72715, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
        Assert.AreEqual("39+QUANTOCK+HILLS+DRIVE+BELLA+VISTA+ARKANSAS+72715+UNITED+STATES+OF+AMERICA",
            sanitizedAddress.ToApiQueryString());
    }

    [TestMethod]
    public void SanitizeAddress_Success_16()
    {
        var results =
            _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(16)!,
                out ValidatedAddress? sanitizedAddress);
        var expectedAddress = new ValidatedAddress
        {
            HouseNumber = "2961",
            Street = "BLUEGRASS",
            StreetDirectionPrefix = Direction.N,
            StreetSuffix = "PLACE",
            City = "FAYETTEVILLE",
            State = "ARKANSAS",
            StateCode = State.AR,
            PostalCode = 72704.ToString(),
            Country = "UNITED STATES OF AMERICA",
            CountryCode = Country.US,
            Formatted = "2961 NORTH BLUEGRASS PLACE, FAYETTEVILLE, ARKANSAS 72704, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
    }

    [TestMethod]
    public void SanitizedAddress_Parallel_Success()
    {
        Parallel.ForEach(_testAddresses, new ParallelOptions { MaxDegreeOfParallelism = 10 }, testAddress =>
        {
            var results = _addressSanitizer.TrySanitize(testAddress.Value, out SanitizedAddress? sanitizedAddress);
            Assert.IsTrue(results.Success);
            Assert.IsNull(results.ErrorMessage);
            Assert.IsNotNull(sanitizedAddress);
        });
    }

    [TestMethod]
    public void SanitizedAddress_Success_17()
    {
        var results =
            _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(17)!,
                out SanitizedAddress? sanitizedAddress);
        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "N10560",
            Street = "WATER",
            StreetSuffix = "STREET",
            City = "LOMIRA",
            State = "WISCONSIN",
            StateCode = State.WI,
            PostalCode = 53048.ToString(),
            Country = "UNITED STATES OF AMERICA",
            CountryCode = Country.US,
            Formatted = "N10560 WATER STREET, LOMIRA, WISCONSIN 53048, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
    }

    [TestMethod]
    public void SanitizedAddress_Success_18()
    {
        var results =
            _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(18)!,
                out SanitizedAddress? sanitizedAddress);
        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "N10560",
            Street = "WATER",
            StreetSuffix = "STREET",
            City = "LOMIRA",
            State = "WISCONSIN",
            StateCode = State.WI,
            PostalCode = 53048.ToString(),
            Country = "UNITED STATES OF AMERICA",
            CountryCode = Country.US,
            Formatted = "N10560 WATER STREET, LOMIRA, WISCONSIN 53048, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
    }

    [TestMethod]
    public void SanitizedAddress_Success_19()
    {
        var results =
            _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(19)!,
                out SanitizedAddress? sanitizedAddress);
        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "W266N2150",
            Street = "CATTAIL",
            StreetSuffix = "COURT",
            City = "PEWAUKEE",
            State = "WISCONSIN",
            StateCode = State.WI,
            PostalCode = 53072.ToString(),
            Country = "UNITED STATES OF AMERICA",
            CountryCode = Country.US,
            Formatted = "W266N2150 CATTAIL COURT, PEWAUKEE, WISCONSIN 53072, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
    }

    [TestMethod]
    public void SanitizedAddress_Success_20()
    {
        var results =
            _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(20)!,
                out SanitizedAddress? sanitizedAddress);
        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "W266N2150",
            Street = "CATTAIL",
            StreetSuffix = "COURT",
            City = "PEWAUKEE",
            State = "WISCONSIN",
            StateCode = State.WI,
            PostalCode = 53072.ToString(),
            Country = "UNITED STATES OF AMERICA",
            CountryCode = Country.US,
            Formatted = "W266N2150 CATTAIL COURT, PEWAUKEE, WISCONSIN 53072, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
    }

    [TestMethod]
    public void SanitizedAddress_Success_21()
    {
        var results =
            _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(21)!,
                out SanitizedAddress? sanitizedAddress);
        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "W6986",
            Street = "COUNTY ROAD F",
            City = "MITCHELL",
            State = "WISCONSIN",
            StateCode = State.WI,
            PostalCode = 53011.ToString(),
            Country = "UNITED STATES OF AMERICA",
            CountryCode = Country.US,
            Formatted = "W6986 COUNTY ROAD F, MITCHELL, WISCONSIN 53011, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
    }

    [TestMethod]
    public void SanitizedAddress_Success_22()
    {
        var results =
            _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(22)!,
                out SanitizedAddress? sanitizedAddress);

        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "1830",
            Street = "E",
            StreetSuffix = "AVENUE",
            City = "MANTECA",
            State = "CALIFORNIA",
            StateCode = State.CA,
            PostalCode = 95336.ToString(),
            Country = "UNITED STATES OF AMERICA",
            CountryCode = Country.US,
            Formatted = "1830 E AVENUE, MANTECA, CALIFORNIA 95336, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
    }

    [TestMethod]
    public void SanitizedAddress_Success_23()
    {
        var results =
            _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(23)!,
                out SanitizedAddress? sanitizedAddress);

        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "436",
            Street = "N",
            StreetSuffix = "ROAD",
            City = "LOS BANOS",
            State = "CALIFORNIA",
            StateCode = State.CA,
            PostalCode = 93635.ToString(),
            Country = "UNITED STATES OF AMERICA",
            CountryCode = Country.US,
            Formatted = "436 N ROAD, LOS BANOS, CALIFORNIA 93635, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
    }

    [TestMethod]
    public void SanitizedAddress_Success_24()
    {
        var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(24)!,
            out SanitizedAddress? sanitizedAddress);

        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "6624",
            Street = "SOUTH",
            StreetSuffix = "DRIVE",
            City = "LOUISVILLE",
            State = "KENTUCKY",
            StateCode = State.KY,
            PostalCode = 40272.ToString(),
            Country = "UNITED STATES OF AMERICA",
            CountryCode = Country.US,
            Formatted = "6624 SOUTH DRIVE, LOUISVILLE, KENTUCKY 40272, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
    }

    [TestMethod]
    public void SanitizedAddress_Success_25()
    {
        var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(25)!,
            out SanitizedAddress? sanitizedAddress);

        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "1761",
            Street = "MAHOGANY",
            StreetSuffix = "CIRCLE",
            City = "MINDEN",
            State = "NEVADA",
            StateCode = State.NV,
            PostalCode = 89423.ToString(),
            Country = "UNITED STATES OF AMERICA",
            CountryCode = Country.US,
            Formatted = "1761 MAHOGANY CIRCLE, MINDEN, NEVADA 89423, UNITED STATES OF AMERICA"
        };


        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
    }

    [TestMethod]
    public void SanitizedAddress_Success_26()
    {
        var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(26)!,
            out SanitizedAddress? sanitizedAddress);

        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "23",
            Street = "23RD",
            StreetSuffix = "AVENUE",
            StreetDirectionSuffix = Direction.W,
            City = "PAHRUMP",
            State = "NEVADA",
            StateCode = State.NV,
            PostalCode = 12345.ToString(),
            Country = "UNITED STATES OF AMERICA",
            CountryCode = Country.US,
            Formatted = "23 23RD AVENUE WEST, PAHRUMP, NEVADA 12345, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
    }

    [TestMethod]
    public void SanitizedAddress_Success_27()
    {
        var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(27)!,
            out SanitizedAddress? sanitizedAddress);

        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "23",
            Street = "23RD",
            StreetSuffix = "AVENUE",
            Unit = "UNIT 23",
            StreetDirectionSuffix = Direction.W,
            City = "PAHRUMP",
            State = "NEVADA",
            StateCode = State.NV,
            PostalCode = 12345.ToString(),
            Country = "UNITED STATES OF AMERICA",
            CountryCode = Country.US,
            Formatted = "23 23RD AVENUE WEST, UNIT 23, PAHRUMP, NEVADA 12345, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
    }

    [TestMethod]
    public void SanitizedAddress_Success_28()
    {
        var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(28)!,
            out SanitizedAddress? sanitizedAddress);

        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "308",
            Street = "MURPHY",
            StreetSuffix = "STREET",
            City = "INTERLACHEN",
            State = "FLORIDA",
            StateCode = State.FL,
            PostalCode = 32148.ToString(),
            Country = "UNITED STATES OF AMERICA",
            CountryCode = Country.US,
            Formatted = "308 MURPHY STREET, INTERLACHEN, FLORIDA 32148, UNITED STATES OF AMERICA"
        };


        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
    }

    [TestMethod]
    public void SanitizedAddress_Success_29()
    {
        var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(29)!,
            out SanitizedAddress? sanitizedAddress);

        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "1702",
            Street = "OCEAN",
            StreetDirectionSuffix = Direction.N,
            StreetSuffix = "BOULEVARD",
            Unit = "PH 51",
            City = "MYRTLE BEACH",
            State = "SOUTH CAROLINA",
            StateCode = State.SC,
            PostalCode = 29577.ToString(),
            Country = "UNITED STATES OF AMERICA",
            CountryCode = Country.US,
            Formatted = "1702 OCEAN BOULEVARD NORTH, PH 51, MYRTLE BEACH, SOUTH CAROLINA 29577, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);

    }

    [TestMethod]
    public void SanitizedAddress_Success_30()
    {
        var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(30)!,
            out SanitizedAddress? sanitizedAddress);

        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "24",
            Street = "SHADOW CREEK",
            StreetSuffix = "COURT",
            City = "FAIRFAX",
            State = "CALIFORNIA",
            StateCode = State.CA,
            PostalCode = 94930.ToString(),
            Country = "UNITED STATES OF AMERICA",
            CountryCode = Country.US,
            Formatted = "24 SHADOW CREEK COURT, FAIRFAX, CALIFORNIA 94930, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
    }

    [TestMethod]
    public void SanitizedAddress_Success_31()
    {
        var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(31)!,
            out SanitizedAddress? sanitizedAddress);

        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "1707",
            Street = "MAHOGANY",
            StreetSuffix = "WAY",
            Unit = "APT 63",
            City = "ANTIOCH",
            State = "CALIFORNIA",
            StateCode = State.CA,
            PostalCode = 94509.ToString(),
            Country = "UNITED STATES OF AMERICA",
            CountryCode = Country.US,
            Formatted = "1707 MAHOGANY WAY, APT 63, ANTIOCH, CALIFORNIA 94509, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
    }

    [TestMethod]
    public void SanitizedAddress_Success_32()
    {
        var results = _addressSanitizer.TrySanitize(_testAddresses.GetValueOrDefault(32)!,
            out SanitizedAddress? sanitizedAddress);

        var expectedAddress = new SanitizedAddress
        {
            HouseNumber = "73450",
            Street = "COUNTRY",
            StreetSuffix = "CLUB",
            Unit = "SPC 345",
            City = "PALM DESERT",
            State = "CALIFORNIA",
            StateCode = State.CA,
            PostalCode = 92260.ToString(),
            Country = "UNITED STATES OF AMERICA",
            CountryCode = Country.US,
            Formatted = "73450 COUNTRY CLUB, SPC 345, PALM DESERT, CALIFORNIA 92260, UNITED STATES OF AMERICA"
        };

        Assert.IsTrue(results.Success);
        Assert.IsNull(results.ErrorMessage);
        Assert.IsNotNull(sanitizedAddress);
        Assert.AreEqual(expectedAddress, sanitizedAddress);
    }

    #endregion

    #region Sanitize Failure Tests

    [TestMethod]
    public void SanitizeAddress_Failed_NullStreetAddress()
    {
        var results = _addressSanitizer.TrySanitize(null, "Janesville", "Wisconsin", "53545", "US",
            out SanitizedAddress? sanitizedAddress);
        Assert.IsFalse(results.Success);
        Assert.IsNotNull(results.ErrorMessage);
        Assert.IsNull(sanitizedAddress);
    }

    [TestMethod]
    public void SanitizeAddress_Failed_EmptyStreetAddress()
    {
        var results = _addressSanitizer.TrySanitize(string.Empty, "Janesville", "Wisconsin", "53545", "US",
            out SanitizedAddress? sanitizedAddress);
        Assert.IsFalse(results.Success);
        Assert.IsNotNull(results.ErrorMessage);
        Assert.IsNull(sanitizedAddress);
    }

    [TestMethod]
    public void SanitizeAddress_Failed_StreetAddressWhiteSpace()
    {
        var results = _addressSanitizer.TrySanitize("  ", "Janesville", "Wisconsin", "53545", "US",
            out SanitizedAddress? sanitizedAddress);
        Assert.IsFalse(results.Success);
        Assert.IsNotNull(results.ErrorMessage);
        Assert.IsNull(sanitizedAddress);
    }


    [TestMethod]
    public void SanitizeAddress_Failed_NullCity()
    {
        var results = _addressSanitizer.TrySanitize("927 Walker St.", null, "Wisconsin", "53545", "US",
            out SanitizedAddress? sanitizedAddress);
        Assert.IsFalse(results.Success);
        Assert.IsNotNull(results.ErrorMessage);
        Assert.IsNull(sanitizedAddress);
    }

    [TestMethod]
    public void SanitizedAddress_Failed_EmptyCity()
    {
        var results = _addressSanitizer.TrySanitize("927 Walker St.", string.Empty, "Wisconsin", "53545", "US",
            out SanitizedAddress? sanitizedAddress);
        Assert.IsFalse(results.Success);
        Assert.IsNotNull(results.ErrorMessage);
        Assert.IsNull(sanitizedAddress);
    }


    [TestMethod]
    public void SanitizedAddress_Failed_NullCity()
    {
        var results = _addressSanitizer.TrySanitize("927 Walker St.", "  ", "Wisconsin", "53545", "US",
            out SanitizedAddress? sanitizedAddress);
        Assert.IsFalse(results.Success);
        Assert.IsNotNull(results.ErrorMessage);
        Assert.IsNull(sanitizedAddress);
    }


    [TestMethod]
    public void SanitizeAddress_Failed_NullState()
    {
        var results = _addressSanitizer.TrySanitize("927 Walker St.", "Janesville", null, "53545", "US",
            out SanitizedAddress? sanitizedAddress);
        Assert.IsFalse(results.Success);
        Assert.IsNotNull(results.ErrorMessage);
        Assert.IsNull(sanitizedAddress);
    }

    [TestMethod]
    public void SanitizedAddress_Failed_EmptyState()
    {
        var results = _addressSanitizer.TrySanitize("927 Walker St.", "Janesville", string.Empty, "53545", "US",
            out SanitizedAddress? sanitizedAddress);
        Assert.IsFalse(results.Success);
        Assert.IsNotNull(results.ErrorMessage);
        Assert.IsNull(sanitizedAddress);
    }

    [TestMethod]
    public void SanitizedAddress_Failed_WhiteSpaceState()
    {
        var results = _addressSanitizer.TrySanitize("927 Walker St.", "Janesville", "  ", "53545", "US",
            out SanitizedAddress? sanitizedAddress);
        Assert.IsFalse(results.Success);
        Assert.IsNotNull(results.ErrorMessage);
        Assert.IsNull(sanitizedAddress);
    }

    [TestMethod]
    public void SanitizeAddress_Failed_NullZipcode()
    {
        var results = _addressSanitizer.TrySanitize("927 Walker St.", "Janesville", "Wisconsin", null, "US",
            out SanitizedAddress? sanitizedAddress);
        Assert.IsFalse(results.Success);
        Assert.IsNotNull(results.ErrorMessage);
        Assert.IsNull(sanitizedAddress);
    }

    [TestMethod]
    public void SanitizeAddress_Failed_EmptyZipCode()
    {
        var results = _addressSanitizer.TrySanitize("927 Walker St.", "Janesville", "Wisconsin", string.Empty, "US",
            out SanitizedAddress? sanitizedAddress);
        Assert.IsFalse(results.Success);
        Assert.IsNotNull(results.ErrorMessage);
        Assert.IsNull(sanitizedAddress);
    }

    [TestMethod]
    public void SanitizedAddress_Failed_WhiteSpaceZipCode()
    {
        var results = _addressSanitizer.TrySanitize("927 Walker St.", "Janesville", "Wisconsin", "  ", "US",
            out SanitizedAddress? sanitizedAddress);
        Assert.IsFalse(results.Success);
        Assert.IsNotNull(results.ErrorMessage);
        Assert.IsNull(sanitizedAddress);
    }

    [TestMethod]
    public void SanitizedAddress_Failed_IncompleteZipCode()
    {
        var results = _addressSanitizer.TrySanitize("927 Walker St.", "Janesville", "Wisconsin", "5354", "US",
            out SanitizedAddress? sanitizedAddress);
        Assert.IsFalse(results.Success);
        Assert.IsNotNull(results.ErrorMessage);
        Assert.IsNull(sanitizedAddress);
    }

    [TestMethod]
    public void SanitizeAddress_Failed_NullCountry()
    {
        var results = _addressSanitizer.TrySanitize("927 Walker St.", "Janesville", "Wisconsin", "53545", null,
            out SanitizedAddress? sanitizedAddress);
        Assert.IsFalse(results.Success);
        Assert.IsNotNull(results.ErrorMessage);
        Assert.IsNull(sanitizedAddress);
    }

    [TestMethod]
    public void SanitizedAddress_Failed_EmptyCountry()
    {
        var results = _addressSanitizer.TrySanitize("927 Walker St.", "Janesville", "Wisconsin", "53545", string.Empty,
            out SanitizedAddress? sanitizedAddress);
        Assert.IsFalse(results.Success);
        Assert.IsNotNull(results.ErrorMessage);
        Assert.IsNull(sanitizedAddress);
    }

    [TestMethod]
    public void SanitizedAddress_Failed_WhiteSpaceCountry()
    {
        var results = _addressSanitizer.TrySanitize("927 Walker St.", "Janesville", "Wisconsin", "53545", "  ",
            out SanitizedAddress? sanitizedAddress);
        Assert.IsFalse(results.Success);
        Assert.IsNotNull(results.ErrorMessage);
        Assert.IsNull(sanitizedAddress);
    }

    #endregion
}