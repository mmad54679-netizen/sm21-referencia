// namespace: System.Globalization
// kind: class
// source: dump.cs lines 71931-71957

internal class HebrewNumber // TypeDefIndex: 718
{
	// Fields
	private static HebrewNumber.HebrewValue[] HebrewValues; // 0x0
	private const int minHebrewNumberCh = 1488;
	private static char maxHebrewNumberCh; // 0x8
	private static readonly HebrewNumber.HS[][] NumberPasingState; // 0x10

	// Methods

	// RVA: 0x2427AA8 Offset: 0x2427AA8 VA: 0x2427AA8
	private void .ctor() { }

	// RVA: 0x2427AB0 Offset: 0x2427AB0 VA: 0x2427AB0
	internal static string ToString(int Number) { }

	// RVA: 0x2427D1C Offset: 0x2427D1C VA: 0x2427D1C
	internal static HebrewNumberParsingState ParseByChar(char ch, ref HebrewNumberParsingContext context) { }

	// RVA: 0x2427F10 Offset: 0x2427F10 VA: 0x2427F10
	internal static bool IsDigit(char ch) { }

	// RVA: 0x2428010 Offset: 0x2428010 VA: 0x2428010
	private static void .cctor() { }
}

// Namespace: 
