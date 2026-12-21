// namespace: System
// kind: class
// source: dump.cs lines 211223-211261

internal class DomainNameHelper // TypeDefIndex: 2575
{
	// Methods

	// RVA: 0x23A027C Offset: 0x23A027C VA: 0x23A027C
	internal static string ParseCanonicalName(string str, int start, int end, ref bool loopback) { }

	// RVA: 0x23A0414 Offset: 0x23A0414 VA: 0x23A0414
	internal static bool IsValid(char* name, ushort pos, ref int returnedEnd, ref bool notCanonical, bool notImplicitFile) { }

	// RVA: 0x23A0640 Offset: 0x23A0640 VA: 0x23A0640
	internal static bool IsValidByIri(char* name, ushort pos, ref int returnedEnd, ref bool notCanonical, bool notImplicitFile) { }

	// RVA: 0x23A0828 Offset: 0x23A0828 VA: 0x23A0828
	internal static string IdnEquivalent(char* hostname, int start, int end, ref bool allAscii, ref bool atLeastOneValidIdn) { }

	// RVA: 0x23A0AA8 Offset: 0x23A0AA8 VA: 0x23A0AA8
	internal static string IdnEquivalent(char* hostname, int start, int end, ref bool allAscii, ref string bidiStrippedHost) { }

	// RVA: 0x23A0CF4 Offset: 0x23A0CF4 VA: 0x23A0CF4
	private static bool IsIdnAce(string input, int index) { }

	// RVA: 0x23A0CA8 Offset: 0x23A0CA8 VA: 0x23A0CA8
	private static bool IsIdnAce(char* input, int index) { }

	// RVA: 0x23A0D90 Offset: 0x23A0D90 VA: 0x23A0D90
	internal static string UnicodeEquivalent(string idnHost, char* hostname, int start, int end) { }

	// RVA: 0x23A0EB8 Offset: 0x23A0EB8 VA: 0x23A0EB8
	internal static string UnicodeEquivalent(char* hostname, int start, int end, ref bool allAscii, ref bool atLeastOneValidIdn) { }

	// RVA: 0x23A0590 Offset: 0x23A0590 VA: 0x23A0590
	private static bool IsASCIILetterOrDigit(char character, ref bool notCanonical) { }

	// RVA: 0x23A05DC Offset: 0x23A05DC VA: 0x23A05DC
	private static bool IsValidDomainLabelCharacter(char character, ref bool notCanonical) { }
}

// Namespace: System
