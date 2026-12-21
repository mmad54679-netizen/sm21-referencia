// namespace: System.Net
// kind: class
// source: dump.cs lines 219556-219586

internal class HeaderInfoTable // TypeDefIndex: 2850
{
	// Fields
	private static Hashtable HeaderHashTable; // 0x0
	private static HeaderInfo UnknownHeaderInfo; // 0x8
	private static HeaderParser SingleParser; // 0x10
	private static HeaderParser MultiParser; // 0x18

	// Properties
	internal HeaderInfo Item { get; }

	// Methods

	// RVA: 0x1A21F00 Offset: 0x1A21F00 VA: 0x1A21F00
	private static string[] ParseSingleValue(string value) { }

	// RVA: 0x1A21FA0 Offset: 0x1A21FA0 VA: 0x1A21FA0
	private static string[] ParseMultiValue(string value) { }

	// RVA: 0x1A2219C Offset: 0x1A2219C VA: 0x1A2219C
	private static void .cctor() { }

	// RVA: 0x1A237D0 Offset: 0x1A237D0 VA: 0x1A237D0
	internal HeaderInfo get_Item(string name) { }

	// RVA: 0x1A238B8 Offset: 0x1A238B8 VA: 0x1A238B8
	public void .ctor() { }
}

// Namespace: System.Net
[FlagsAttribute] // RVA: 0xDA3B28 Offset: 0xDA3B28 VA: 0xDA3B28
