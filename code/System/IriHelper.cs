// namespace: System
// kind: class
// source: dump.cs lines 210315-210334

internal static class IriHelper // TypeDefIndex: 2556
{
	// Methods

	// RVA: 0x23A6350 Offset: 0x23A6350 VA: 0x23A6350
	internal static bool CheckIriUnicodeRange(char unicode, bool isQuery) { }

	// RVA: 0x23A63A8 Offset: 0x23A63A8 VA: 0x23A63A8
	internal static bool CheckIriUnicodeRange(char highSurr, char lowSurr, ref bool surrogatePair, bool isQuery) { }

	// RVA: 0x23A6864 Offset: 0x23A6864 VA: 0x23A6864
	internal static bool CheckIsReserved(char ch, UriComponents component) { }

	// RVA: 0x23A69C8 Offset: 0x23A69C8 VA: 0x23A69C8
	internal static string EscapeUnescapeIri(char* pInput, int start, int end, UriComponents component) { }
}

// Namespace: System
[TypeConverterAttribute] // RVA: 0xDA2D8C Offset: 0xDA2D8C VA: 0xDA2D8C
[Serializable]
