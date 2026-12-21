// namespace: System.Globalization
// kind: class
// source: dump.cs lines 69307-69453

internal class CalendricalCalculationsHelper // TypeDefIndex: 683
{
	// Fields
	private const double FullCircleOfArc = 360;
	private const int HalfCircleOfArc = 180;
	private const double TwelveHours = 0.5;
	private const double Noon2000Jan01 = 730120.5;
	internal const double MeanTropicalYearInDays = 365.242189;
	private const double MeanSpeedOfSun = 1.0145616361111112;
	private const double LongitudeSpring = 0;
	private const double TwoDegreesAfterSpring = 2;
	private const int SecondsPerDay = 86400;
	private const int DaysInUniformLengthCentury = 36525;
	private const int SecondsPerMinute = 60;
	private const int MinutesPerDegree = 60;
	private static long StartOf1810; // 0x0
	private static long StartOf1900Century; // 0x8
	private static double[] Coefficients1900to1987; // 0x10
	private static double[] Coefficients1800to1899; // 0x18
	private static double[] Coefficients1700to1799; // 0x20
	private static double[] Coefficients1620to1699; // 0x28
	private static double[] LambdaCoefficients; // 0x30
	private static double[] AnomalyCoefficients; // 0x38
	private static double[] EccentricityCoefficients; // 0x40
	private static double[] Coefficients; // 0x48
	private static double[] CoefficientsA; // 0x50
	private static double[] CoefficientsB; // 0x58
	private static CalendricalCalculationsHelper.EphemerisCorrectionAlgorithmMap[] EphemerisCorrectionTable; // 0x60

	// Methods

	// RVA: 0x212B7E4 Offset: 0x212B7E4 VA: 0x212B7E4
	private static double RadiansFromDegrees(double degree) { }

	// RVA: 0x212B800 Offset: 0x212B800 VA: 0x212B800
	private static double SinOfDegree(double degree) { }

	// RVA: 0x212B8A4 Offset: 0x212B8A4 VA: 0x212B8A4
	private static double CosOfDegree(double degree) { }

	// RVA: 0x212B948 Offset: 0x212B948 VA: 0x212B948
	private static double TanOfDegree(double degree) { }

	// RVA: 0x212B9EC Offset: 0x212B9EC VA: 0x212B9EC
	public static double Angle(int degrees, int minutes, double seconds) { }

	// RVA: 0x212BA10 Offset: 0x212BA10 VA: 0x212BA10
	private static double Obliquity(double julianCenturies) { }

	// RVA: 0x212BAF0 Offset: 0x212BAF0 VA: 0x212BAF0
	internal static long GetNumberOfDays(DateTime date) { }

	// RVA: 0x212BB38 Offset: 0x212BB38 VA: 0x212BB38
	private static int GetGregorianYear(double numberOfDays) { }

	// RVA: 0x212BC30 Offset: 0x212BC30 VA: 0x212BC30
	private static double Reminder(double divisor, double dividend) { }

	// RVA: 0x212BCAC Offset: 0x212BCAC VA: 0x212BCAC
	private static double NormalizeLongitude(double longitude) { }

	// RVA: 0x212BD34 Offset: 0x212BD34 VA: 0x212BD34
	public static double AsDayFraction(double longitude) { }

	// RVA: 0x212BA88 Offset: 0x212BA88 VA: 0x212BA88
	private static double PolynomialSum(double[] coefficients, double indeterminate) { }

	// RVA: 0x212BD44 Offset: 0x212BD44 VA: 0x212BD44
	private static double CenturiesFrom1900(int gregorianYear) { }

	// RVA: 0x212BE1C Offset: 0x212BE1C VA: 0x212BE1C
	private static double DefaultEphemerisCorrection(int gregorianYear) { }

	// RVA: 0x212BF48 Offset: 0x212BF48 VA: 0x212BF48
	private static double EphemerisCorrection1988to2019(int gregorianYear) { }

	// RVA: 0x212BF60 Offset: 0x212BF60 VA: 0x212BF60
	private static double EphemerisCorrection1900to1987(int gregorianYear) { }

	// RVA: 0x212BFD4 Offset: 0x212BFD4 VA: 0x212BFD4
	private static double EphemerisCorrection1800to1899(int gregorianYear) { }

	// RVA: 0x212C048 Offset: 0x212C048 VA: 0x212C048
	private static double EphemerisCorrection1700to1799(int gregorianYear) { }

	// RVA: 0x212C0D8 Offset: 0x212C0D8 VA: 0x212C0D8
	private static double EphemerisCorrection1620to1699(int gregorianYear) { }

	// RVA: 0x212C168 Offset: 0x212C168 VA: 0x212C168
	private static double EphemerisCorrection(double time) { }

	// RVA: 0x212C358 Offset: 0x212C358 VA: 0x212C358
	public static double JulianCenturies(double moment) { }

	// RVA: 0x212C3E4 Offset: 0x212C3E4 VA: 0x212C3E4
	private static bool IsNegative(double value) { }

	// RVA: 0x212C460 Offset: 0x212C460 VA: 0x212C460
	private static double CopySign(double value, double sign) { }

	// RVA: 0x212C4F0 Offset: 0x212C4F0 VA: 0x212C4F0
	private static double EquationOfTime(double time) { }

	// RVA: 0x212C6E4 Offset: 0x212C6E4 VA: 0x212C6E4
	private static double AsLocalTime(double apparentMidday, double longitude) { }

	// RVA: 0x212C768 Offset: 0x212C768 VA: 0x212C768
	public static double Midday(double date, double longitude) { }

	// RVA: 0x212C7F4 Offset: 0x212C7F4 VA: 0x212C7F4
	private static double InitLongitude(double longitude) { }

	// RVA: 0x212C878 Offset: 0x212C878 VA: 0x212C878
	public static double MiddayAtPersianObservationSite(double date) { }

	// RVA: 0x212C8F4 Offset: 0x212C8F4 VA: 0x212C8F4
	private static double PeriodicTerm(double julianCenturies, int x, double y, double z) { }

	// RVA: 0x212C984 Offset: 0x212C984 VA: 0x212C984
	private static double SumLongSequenceOfPeriodicTerms(double julianCenturies) { }

	// RVA: 0x212D19C Offset: 0x212D19C VA: 0x212D19C
	private static double Aberration(double julianCenturies) { }

	// RVA: 0x212D238 Offset: 0x212D238 VA: 0x212D238
	private static double Nutation(double julianCenturies) { }

	// RVA: 0x212D300 Offset: 0x212D300 VA: 0x212D300
	public static double Compute(double time) { }

	// RVA: 0x212D3C8 Offset: 0x212D3C8 VA: 0x212D3C8
	public static double AsSeason(double longitude) { }

	// RVA: 0x212D3E0 Offset: 0x212D3E0 VA: 0x212D3E0
	private static double EstimatePrior(double longitude, double time) { }

	// RVA: 0x212D4CC Offset: 0x212D4CC VA: 0x212D4CC
	internal static long PersianNewYearOnOrBefore(long numberOfDays) { }

	// RVA: 0x212D5D0 Offset: 0x212D5D0 VA: 0x212D5D0
	public void .ctor() { }

	// RVA: 0x212D5D8 Offset: 0x212D5D8 VA: 0x212D5D8
	private static void .cctor() { }
}

// Namespace: 
