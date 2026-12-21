// namespace: System.Net.Http.Headers
// kind: class
// source: dump.cs lines 336143-336195

public class ProductHeaderValue : ICloneable // TypeDefIndex: 5589
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDFABA0 Offset: 0xDFABA0 VA: 0xDFABA0
	private string <Name>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDFABB0 Offset: 0xDFABB0 VA: 0xDFABB0
	private string <Version>k__BackingField; // 0x18

	// Properties
	public string Name { get; set; }
	public string Version { get; set; }

	// Methods

	// RVA: 0x1C16384 Offset: 0x1C16384 VA: 0x1C16384
	internal void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB31C Offset: 0xDFB31C VA: 0xDFB31C
	// RVA: 0x1C1638C Offset: 0x1C1638C VA: 0x1C1638C
	public string get_Name() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB32C Offset: 0xDFB32C VA: 0xDFB32C
	// RVA: 0x1C16394 Offset: 0x1C16394 VA: 0x1C16394
	internal void set_Name(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB33C Offset: 0xDFB33C VA: 0xDFB33C
	// RVA: 0x1C1639C Offset: 0x1C1639C VA: 0x1C1639C
	public string get_Version() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB34C Offset: 0xDFB34C VA: 0xDFB34C
	// RVA: 0x1C163A4 Offset: 0x1C163A4 VA: 0x1C163A4
	internal void set_Version(string value) { }

	// RVA: 0x1C163AC Offset: 0x1C163AC VA: 0x1C163AC Slot: 4
	private object System.ICloneable.Clone() { }

	// RVA: 0x1C163B4 Offset: 0x1C163B4 VA: 0x1C163B4 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1C16480 Offset: 0x1C16480 VA: 0x1C16480 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1C164F0 Offset: 0x1C164F0 VA: 0x1C164F0
	internal static bool TryParse(string input, int minimalCount, out List<ProductHeaderValue> result) { }

	// RVA: 0x1C16590 Offset: 0x1C16590 VA: 0x1C16590
	private static bool TryParseElement(Lexer lexer, out ProductHeaderValue parsedValue, out Token t) { }

	// RVA: 0x1C16718 Offset: 0x1C16718 VA: 0x1C16718 Slot: 3
	public override string ToString() { }
}

// Namespace: System.Net.Http.Headers
