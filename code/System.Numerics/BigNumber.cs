// namespace: System.Numerics
// kind: class
// source: dump.cs lines 308696-308731

internal static class BigNumber // TypeDefIndex: 4997
{
	// Methods

	// RVA: 0x2B482F0 Offset: 0x2B482F0 VA: 0x2B482F0
	internal static bool TryValidateParseStyleInteger(NumberStyles style, out ArgumentException e) { }

	// RVA: 0x2B483CC Offset: 0x2B483CC VA: 0x2B483CC
	internal static bool TryParseBigInteger(ReadOnlySpan<char> value, NumberStyles style, NumberFormatInfo info, out BigInteger result) { }

	// RVA: 0x2B449F8 Offset: 0x2B449F8 VA: 0x2B449F8
	internal static BigInteger ParseBigInteger(string value, NumberStyles style, NumberFormatInfo info) { }

	// RVA: 0x2B48944 Offset: 0x2B48944 VA: 0x2B48944
	private static ReadOnlySpan<char> AsReadOnlySpan(string s) { }

	// RVA: 0x2B489C0 Offset: 0x2B489C0 VA: 0x2B489C0
	internal static BigInteger ParseBigInteger(ReadOnlySpan<char> value, NumberStyles style, NumberFormatInfo info) { }

	// RVA: 0x2B48598 Offset: 0x2B48598 VA: 0x2B48598
	private static bool HexNumberToBigInteger(ref BigNumber.BigNumberBuffer number, ref BigInteger value) { }

	// RVA: 0x2B4874C Offset: 0x2B4874C VA: 0x2B4874C
	private static bool NumberToBigInteger(ref BigNumber.BigNumberBuffer number, ref BigInteger value) { }

	// RVA: 0x2B48B20 Offset: 0x2B48B20 VA: 0x2B48B20
	internal static char ParseFormatSpecifier(string format, out int digits) { }

	// RVA: 0x2B48CCC Offset: 0x2B48CCC VA: 0x2B48CCC
	private static string FormatBigIntegerToHexString(BigInteger value, char format, int digits, NumberFormatInfo info) { }

	// RVA: 0x2B454FC Offset: 0x2B454FC VA: 0x2B454FC
	internal static string FormatBigInteger(BigInteger value, string format, NumberFormatInfo info) { }
}

// Namespace: 
