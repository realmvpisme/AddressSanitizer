// ReSharper disable InconsistentNaming
#pragma warning disable CA2211
namespace CompMagic.AddressSanitizer.Locations.Subdivisions;

public class USState : SubLocation
{
    public USState(int id, string code, string name) : base(id, code, name, Country.US) { }

    public static USState AL = new(1, nameof(AL), "Alabama");
    public static USState AK = new(2, nameof(AK), "Alaska");
    public static USState AZ = new(3, nameof(AZ), "Arizona");
    public static USState AR = new(4, nameof(AR), "Arkansas");
    public static USState CA = new(5, nameof(CA), "California");
    public static USState CO = new(6, nameof(CO), "Colorado");
    public static USState CT = new(7, nameof(CT), "Connecticut");
    public static USState DE = new(8, nameof(DE), "Delaware");
    public static USState FL = new(9, nameof(FL), "Florida");
    public static USState GA = new(10, nameof(GA), "Georgia");
    public static USState HI = new(11, nameof(HI), "Hawaii");
    public static USState ID = new(12, nameof(ID), "Idaho");
    public static USState IL = new(13, nameof(IL), "Illinois");
    public static USState IN = new(14, nameof(IN), "Indiana");
    public static USState IA = new(15, nameof(IA), "Iowa");
    public static USState KS = new(16, nameof(KS), "Kansas");
    public static USState KY = new(17, nameof(KY), "Kentucky");
    public static USState LA = new(18, nameof(LA), "Louisiana");
    public static USState ME = new(19, nameof(ME), "Maine");
    public static USState MD = new(20, nameof(MD), "Maryland");
    public static USState MA = new(21, nameof(MA), "Massachusetts");
    public static USState MI = new(22, nameof(MI), "Michigan");
    public static USState MN = new(23, nameof(MN), "Minnesota");
    public static USState MS = new(24, nameof(MS), "Mississippi");
    public static USState MO = new(25, nameof(MO), "Missouri");
    public static USState MT = new(26, nameof(MT), "Montana");
    public static USState NE = new(27, nameof(NE), "Nebraska");
    public static USState NV = new(28, nameof(NV), "Nevada");
    public static USState NH = new(29, nameof(NH), "New Hampshire");
    public static USState NJ = new(30, nameof(NJ), "New Jersey");
    public static USState NM = new(31, nameof(NM), "New Mexico");
    public static USState NY = new(32, nameof(NY), "New York");
    public static USState NC = new(33, nameof(NC), "North Carolina");
    public static USState ND = new(34, nameof(ND), "North Dakota");
    public static USState OH = new(35, nameof(OH), "Ohio");
    public static USState OK = new(36, nameof(OK), "Oklahoma");
    public static USState OR = new(37, nameof(OR), "Oregon");
    public static USState PA = new(38, nameof(PA), "Pennsylvania");
    public static USState RI = new(39, nameof(RI), "Rhode Island");
    public static USState SC = new(40, nameof(SC), "South Carolina");
    public static USState SD = new(41, nameof(SD), "South Dakota");
    public static USState TN = new(42, nameof(TN), "Tennessee");
    public static USState TX = new(43, nameof(TX), "Texas");
    public static USState UT = new(44, nameof(UT), "Utah");
    public static USState VT = new(45, nameof(VT), "Vermont");
    public static USState VA = new(46, nameof(VA), "Virginia");
    public static USState WA = new(47, nameof(WA), "Washington");
    public static USState WV = new(48, nameof(WV), "West Virginia");
    public static USState WI = new(49, nameof(WI), "Wisconsin");
    public static USState WY = new(50, nameof(WY), "Wyoming");
    public static USState DC = new(51, nameof(DC), "District of Columbia");
}