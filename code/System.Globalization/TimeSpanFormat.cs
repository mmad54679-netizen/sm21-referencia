// namespace: System.Globalization
// kind: class
// source: dump.cs lines 73743-73767

internal static class TimeSpanFormat // TypeDefIndex: 737
{
	// Fields
	internal static readonly TimeSpanFormat.FormatLiterals PositiveInvariantFormatLiterals; // 0x0
	internal static readonly TimeSpanFormat.FormatLiterals NegativeInvariantFormatLiterals; // 0x28

	// Methods

	// RVA: 0x1E0FE0C Offset: 0x1E0FE0C VA: 0x1E0FE0C
	private static string IntToString(int n, int digits) { }

	// RVA: 0x1E0FE24 Offset: 0x1E0FE24 VA: 0x1E0FE24
	internal static string Format(TimeSpan value, string format, IFormatProvider formatProvider) { }

	// RVA: 0x1E10068 Offset: 0x1E10068 VA: 0x1E10068
	private static string FormatStandard(TimeSpan value, bool isInvariant, string format, TimeSpanFormat.Pattern pattern) { }

	// RVA: 0x1E1056C Offset: 0x1E1056C VA: 0x1E1056C
	internal static string FormatCustomized(TimeSpan value, string format, DateTimeFormatInfo dtfi) { }

	// RVA: 0x1E11268 Offset: 0x1E11268 VA: 0x1E11268
	private static void .cctor() { }
}

// Namespace: 
