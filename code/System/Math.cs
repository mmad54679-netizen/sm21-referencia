// namespace: System
// kind: class
// source: dump.cs lines 49668-49897

public static class Math // TypeDefIndex: 266
{
	// Fields
	private static double doubleRoundLimit; // 0x0
	private const int maxRoundingDigits = 15;
	private static double[] roundPower10Double; // 0x8
	public const double PI = 3.141592653589793;
	public const double E = 2.718281828459045;

	// Methods

	// RVA: 0x1FD71B0 Offset: 0x1FD71B0 VA: 0x1FD71B0
	public static double Acos(double d) { }

	// RVA: 0x1FD71B4 Offset: 0x1FD71B4 VA: 0x1FD71B4
	public static double Asin(double d) { }

	// RVA: 0x1FD71B8 Offset: 0x1FD71B8 VA: 0x1FD71B8
	public static double Atan(double d) { }

	// RVA: 0x1FD71BC Offset: 0x1FD71BC VA: 0x1FD71BC
	public static double Atan2(double y, double x) { }

	// RVA: 0x1FD71C0 Offset: 0x1FD71C0 VA: 0x1FD71C0
	public static Decimal Ceiling(Decimal d) { }

	// RVA: 0x1FD7238 Offset: 0x1FD7238 VA: 0x1FD7238
	public static double Ceiling(double a) { }

	// RVA: 0x1FD7240 Offset: 0x1FD7240 VA: 0x1FD7240
	public static double Cos(double d) { }

	// RVA: 0x1FD7244 Offset: 0x1FD7244 VA: 0x1FD7244
	public static Decimal Floor(Decimal d) { }

	// RVA: 0x1FD72BC Offset: 0x1FD72BC VA: 0x1FD72BC
	public static double Floor(double d) { }

	// RVA: 0x1FD72C4 Offset: 0x1FD72C4 VA: 0x1FD72C4
	private static double InternalRound(double value, int digits, MidpointRounding mode) { }

	// RVA: 0x1FD756C Offset: 0x1FD756C VA: 0x1FD756C
	private static double InternalTruncate(double d) { }

	// RVA: 0x1FD75D8 Offset: 0x1FD75D8 VA: 0x1FD75D8
	public static double Sin(double a) { }

	// RVA: 0x1FD75DC Offset: 0x1FD75DC VA: 0x1FD75DC
	public static double Tan(double a) { }

	// RVA: 0x1FD75E0 Offset: 0x1FD75E0 VA: 0x1FD75E0
	public static double Round(double a) { }

	// RVA: 0x1FD7660 Offset: 0x1FD7660 VA: 0x1FD7660
	public static double Round(double value, int digits) { }

	// RVA: 0x1FD773C Offset: 0x1FD773C VA: 0x1FD773C
	public static double Round(double value, int digits, MidpointRounding mode) { }

	// RVA: 0x1FD7908 Offset: 0x1FD7908 VA: 0x1FD7908
	public static Decimal Round(Decimal d) { }

	// RVA: 0x1FD7984 Offset: 0x1FD7984 VA: 0x1FD7984
	public static Decimal Round(Decimal d, int decimals, MidpointRounding mode) { }

	// RVA: 0x1FD74A8 Offset: 0x1FD74A8 VA: 0x1FD74A8
	private static double SplitFractionDouble(double* value) { }

	// RVA: 0x1FD7A14 Offset: 0x1FD7A14 VA: 0x1FD7A14
	public static Decimal Truncate(Decimal d) { }

	// RVA: 0x1FD7A8C Offset: 0x1FD7A8C VA: 0x1FD7A8C
	public static double Truncate(double d) { }

	[ReliabilityContractAttribute] // RVA: 0xD97F58 Offset: 0xD97F58 VA: 0xD97F58
	// RVA: 0x1FD7AF8 Offset: 0x1FD7AF8 VA: 0x1FD7AF8
	public static double Sqrt(double d) { }

	// RVA: 0x1FD7B10 Offset: 0x1FD7B10 VA: 0x1FD7B10
	public static double Log(double d) { }

	// RVA: 0x1FD7B14 Offset: 0x1FD7B14 VA: 0x1FD7B14
	public static double Log10(double d) { }

	// RVA: 0x1FD7B18 Offset: 0x1FD7B18 VA: 0x1FD7B18
	public static double Exp(double d) { }

	// RVA: 0x1FD7B1C Offset: 0x1FD7B1C VA: 0x1FD7B1C
	public static double Pow(double x, double y) { }

	[CLSCompliantAttribute] // RVA: 0xD97F70 Offset: 0xD97F70 VA: 0xD97F70
	// RVA: 0x1FD7B20 Offset: 0x1FD7B20 VA: 0x1FD7B20
	public static sbyte Abs(sbyte value) { }

	// RVA: 0x1FD7B9C Offset: 0x1FD7B9C VA: 0x1FD7B9C
	private static sbyte AbsHelper(sbyte value) { }

	// RVA: 0x1FD7C6C Offset: 0x1FD7C6C VA: 0x1FD7C6C
	public static int Abs(int value) { }

	// RVA: 0x1FD7CE4 Offset: 0x1FD7CE4 VA: 0x1FD7CE4
	private static int AbsHelper(int value) { }

	// RVA: 0x1FD7D80 Offset: 0x1FD7D80 VA: 0x1FD7D80
	public static long Abs(long value) { }

	// RVA: 0x1FD7DF8 Offset: 0x1FD7DF8 VA: 0x1FD7DF8
	private static long AbsHelper(long value) { }

	// RVA: 0x1FD7E94 Offset: 0x1FD7E94 VA: 0x1FD7E94
	public static float Abs(float value) { }

	// RVA: 0x1FD7E9C Offset: 0x1FD7E9C VA: 0x1FD7E9C
	public static double Abs(double value) { }

	// RVA: 0x1FD7EA4 Offset: 0x1FD7EA4 VA: 0x1FD7EA4
	public static Decimal Abs(Decimal value) { }

	[CLSCompliantAttribute] // RVA: 0xD97F84 Offset: 0xD97F84 VA: 0xD97F84
	[ReliabilityContractAttribute] // RVA: 0xD97F84 Offset: 0xD97F84 VA: 0xD97F84
	// RVA: 0x1FD7F1C Offset: 0x1FD7F1C VA: 0x1FD7F1C
	public static sbyte Max(sbyte val1, sbyte val2) { }

	[ReliabilityContractAttribute] // RVA: 0xD97FC8 Offset: 0xD97FC8 VA: 0xD97FC8
	// RVA: 0x1FD7F2C Offset: 0x1FD7F2C VA: 0x1FD7F2C
	public static byte Max(byte val1, byte val2) { }

	[ReliabilityContractAttribute] // RVA: 0xD97FE0 Offset: 0xD97FE0 VA: 0xD97FE0
	// RVA: 0x1FD7F3C Offset: 0x1FD7F3C VA: 0x1FD7F3C
	public static short Max(short val1, short val2) { }

	[ReliabilityContractAttribute] // RVA: 0xD97FF8 Offset: 0xD97FF8 VA: 0xD97FF8
	[CLSCompliantAttribute] // RVA: 0xD97FF8 Offset: 0xD97FF8 VA: 0xD97FF8
	// RVA: 0x1FD7F4C Offset: 0x1FD7F4C VA: 0x1FD7F4C
	public static ushort Max(ushort val1, ushort val2) { }

	[ReliabilityContractAttribute] // RVA: 0xD9803C Offset: 0xD9803C VA: 0xD9803C
	// RVA: 0x1FD7F5C Offset: 0x1FD7F5C VA: 0x1FD7F5C
	public static int Max(int val1, int val2) { }

	[CLSCompliantAttribute] // RVA: 0xD98054 Offset: 0xD98054 VA: 0xD98054
	[ReliabilityContractAttribute] // RVA: 0xD98054 Offset: 0xD98054 VA: 0xD98054
	// RVA: 0x1FD7F68 Offset: 0x1FD7F68 VA: 0x1FD7F68
	public static uint Max(uint val1, uint val2) { }

	[ReliabilityContractAttribute] // RVA: 0xD98098 Offset: 0xD98098 VA: 0xD98098
	// RVA: 0x1FD7F74 Offset: 0x1FD7F74 VA: 0x1FD7F74
	public static long Max(long val1, long val2) { }

	[ReliabilityContractAttribute] // RVA: 0xD980B0 Offset: 0xD980B0 VA: 0xD980B0
	[CLSCompliantAttribute] // RVA: 0xD980B0 Offset: 0xD980B0 VA: 0xD980B0
	// RVA: 0x1FD7F80 Offset: 0x1FD7F80 VA: 0x1FD7F80
	public static ulong Max(ulong val1, ulong val2) { }

	[ReliabilityContractAttribute] // RVA: 0xD980F4 Offset: 0xD980F4 VA: 0xD980F4
	// RVA: 0x1FD7F8C Offset: 0x1FD7F8C VA: 0x1FD7F8C
	public static float Max(float val1, float val2) { }

	[ReliabilityContractAttribute] // RVA: 0xD9810C Offset: 0xD9810C VA: 0xD9810C
	// RVA: 0x1FD7FD0 Offset: 0x1FD7FD0 VA: 0x1FD7FD0
	public static double Max(double val1, double val2) { }

	[ReliabilityContractAttribute] // RVA: 0xD98124 Offset: 0xD98124 VA: 0xD98124
	// RVA: 0x1FD8060 Offset: 0x1FD8060 VA: 0x1FD8060
	public static Decimal Max(Decimal val1, Decimal val2) { }

	[ReliabilityContractAttribute] // RVA: 0xD9813C Offset: 0xD9813C VA: 0xD9813C
	[CLSCompliantAttribute] // RVA: 0xD9813C Offset: 0xD9813C VA: 0xD9813C
	// RVA: 0x1FD80F0 Offset: 0x1FD80F0 VA: 0x1FD80F0
	public static sbyte Min(sbyte val1, sbyte val2) { }

	[ReliabilityContractAttribute] // RVA: 0xD98180 Offset: 0xD98180 VA: 0xD98180
	// RVA: 0x1FD8100 Offset: 0x1FD8100 VA: 0x1FD8100
	public static byte Min(byte val1, byte val2) { }

	[ReliabilityContractAttribute] // RVA: 0xD98198 Offset: 0xD98198 VA: 0xD98198
	// RVA: 0x1FD8110 Offset: 0x1FD8110 VA: 0x1FD8110
	public static short Min(short val1, short val2) { }

	[CLSCompliantAttribute] // RVA: 0xD981B0 Offset: 0xD981B0 VA: 0xD981B0
	[ReliabilityContractAttribute] // RVA: 0xD981B0 Offset: 0xD981B0 VA: 0xD981B0
	// RVA: 0x1FD8120 Offset: 0x1FD8120 VA: 0x1FD8120
	public static ushort Min(ushort val1, ushort val2) { }

	[ReliabilityContractAttribute] // RVA: 0xD981F4 Offset: 0xD981F4 VA: 0xD981F4
	// RVA: 0x1FD8130 Offset: 0x1FD8130 VA: 0x1FD8130
	public static int Min(int val1, int val2) { }

	[CLSCompliantAttribute] // RVA: 0xD9820C Offset: 0xD9820C VA: 0xD9820C
	[ReliabilityContractAttribute] // RVA: 0xD9820C Offset: 0xD9820C VA: 0xD9820C
	// RVA: 0x1FD813C Offset: 0x1FD813C VA: 0x1FD813C
	public static uint Min(uint val1, uint val2) { }

	[ReliabilityContractAttribute] // RVA: 0xD98250 Offset: 0xD98250 VA: 0xD98250
	// RVA: 0x1FD8148 Offset: 0x1FD8148 VA: 0x1FD8148
	public static long Min(long val1, long val2) { }

	[ReliabilityContractAttribute] // RVA: 0xD98268 Offset: 0xD98268 VA: 0xD98268
	[CLSCompliantAttribute] // RVA: 0xD98268 Offset: 0xD98268 VA: 0xD98268
	// RVA: 0x1FD8154 Offset: 0x1FD8154 VA: 0x1FD8154
	public static ulong Min(ulong val1, ulong val2) { }

	[ReliabilityContractAttribute] // RVA: 0xD982AC Offset: 0xD982AC VA: 0xD982AC
	// RVA: 0x1FD8160 Offset: 0x1FD8160 VA: 0x1FD8160
	public static float Min(float val1, float val2) { }

	[ReliabilityContractAttribute] // RVA: 0xD982C4 Offset: 0xD982C4 VA: 0xD982C4
	// RVA: 0x1FD81A4 Offset: 0x1FD81A4 VA: 0x1FD81A4
	public static double Min(double val1, double val2) { }

	[ReliabilityContractAttribute] // RVA: 0xD982DC Offset: 0xD982DC VA: 0xD982DC
	// RVA: 0x1FD8234 Offset: 0x1FD8234 VA: 0x1FD8234
	public static Decimal Min(Decimal val1, Decimal val2) { }

	// RVA: 0x1FD82C4 Offset: 0x1FD82C4 VA: 0x1FD82C4
	public static double Log(double a, double newBase) { }

	// RVA: 0x1FD8408 Offset: 0x1FD8408 VA: 0x1FD8408
	public static int Sign(float value) { }

	// RVA: 0x1FD74AC Offset: 0x1FD74AC VA: 0x1FD74AC
	public static int Sign(double value) { }

	// RVA: 0x1FD84C8 Offset: 0x1FD84C8 VA: 0x1FD84C8
	private static void .cctor() { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8DEA4 Offset: 0xD8DEA4 VA: 0xD8DEA4
[Serializable]
