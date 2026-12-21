// namespace: TMPro
// kind: class
// source: dump.cs lines 396492-396538

public class TMP_TextParsingUtilities // TypeDefIndex: 7161
{
	// Fields
	private static readonly TMP_TextParsingUtilities s_Instance; // 0x0
	private const string k_LookupStringL = "-------------------------------- !-#$%&-()*+,-./0123456789:;<=>?@abcdefghijklmnopqrstuvwxyz[-]^_`abcdefghijklmnopqrstuvwxyz{|}~-";
	private const string k_LookupStringU = "-------------------------------- !-#$%&-()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[-]^_`ABCDEFGHIJKLMNOPQRSTUVWXYZ{|}~-";

	// Properties
	public static TMP_TextParsingUtilities instance { get; }

	// Methods

	// RVA: 0x1A2B00C Offset: 0x1A2B00C VA: 0x1A2B00C
	private static void .cctor() { }

	// RVA: 0x1A2B078 Offset: 0x1A2B078 VA: 0x1A2B078
	public static TMP_TextParsingUtilities get_instance() { }

	// RVA: 0x1A2B0E0 Offset: 0x1A2B0E0 VA: 0x1A2B0E0
	public static uint GetHashCode(string s) { }

	// RVA: 0x1A2B230 Offset: 0x1A2B230 VA: 0x1A2B230
	public static int GetHashCodeCaseSensitive(string s) { }

	// RVA: 0x1A2B2A8 Offset: 0x1A2B2A8 VA: 0x1A2B2A8
	public static char ToLowerASCIIFast(char c) { }

	// RVA: 0x1A2B1B4 Offset: 0x1A2B1B4 VA: 0x1A2B1B4
	public static char ToUpperASCIIFast(char c) { }

	// RVA: 0x1A2B324 Offset: 0x1A2B324 VA: 0x1A2B324
	public static uint ToUpperASCIIFast(uint c) { }

	// RVA: 0x1A2B3A0 Offset: 0x1A2B3A0 VA: 0x1A2B3A0
	public static uint ToLowerASCIIFast(uint c) { }

	// RVA: 0x1A2B41C Offset: 0x1A2B41C VA: 0x1A2B41C
	public static bool IsHighSurrogate(uint c) { }

	// RVA: 0x1A2B430 Offset: 0x1A2B430 VA: 0x1A2B430
	public static bool IsLowSurrogate(uint c) { }

	// RVA: 0x1A2B070 Offset: 0x1A2B070 VA: 0x1A2B070
	public void .ctor() { }
}

// Namespace: TMPro
