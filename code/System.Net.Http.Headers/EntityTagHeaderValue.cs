// namespace: System.Net.Http.Headers
// kind: class
// source: dump.cs lines 334768-334827

public class EntityTagHeaderValue : ICloneable // TypeDefIndex: 5553
{
	// Fields
	private static readonly EntityTagHeaderValue any; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xDFAB40 Offset: 0xDFAB40 VA: 0xDFAB40
	private bool <IsWeak>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDFAB50 Offset: 0xDFAB50 VA: 0xDFAB50
	private string <Tag>k__BackingField; // 0x18

	// Properties
	public bool IsWeak { get; set; }
	public string Tag { get; set; }

	// Methods

	// RVA: 0x1C0F20C Offset: 0x1C0F20C VA: 0x1C0F20C
	internal void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB1A8 Offset: 0xDFB1A8 VA: 0xDFB1A8
	// RVA: 0x1C0F214 Offset: 0x1C0F214 VA: 0x1C0F214
	public bool get_IsWeak() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB1B8 Offset: 0xDFB1B8 VA: 0xDFB1B8
	// RVA: 0x1C0F21C Offset: 0x1C0F21C VA: 0x1C0F21C
	internal void set_IsWeak(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB1C8 Offset: 0xDFB1C8 VA: 0xDFB1C8
	// RVA: 0x1C0F228 Offset: 0x1C0F228 VA: 0x1C0F228
	public string get_Tag() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB1D8 Offset: 0xDFB1D8 VA: 0xDFB1D8
	// RVA: 0x1C0F230 Offset: 0x1C0F230 VA: 0x1C0F230
	internal void set_Tag(string value) { }

	// RVA: 0x1C0F238 Offset: 0x1C0F238 VA: 0x1C0F238 Slot: 4
	private object System.ICloneable.Clone() { }

	// RVA: 0x1C0F240 Offset: 0x1C0F240 VA: 0x1C0F240 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1C0F308 Offset: 0x1C0F308 VA: 0x1C0F308 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1C0F35C Offset: 0x1C0F35C VA: 0x1C0F35C
	public static bool TryParse(string input, out EntityTagHeaderValue parsedValue) { }

	// RVA: 0x1C0F448 Offset: 0x1C0F448 VA: 0x1C0F448
	private static bool TryParseElement(Lexer lexer, out EntityTagHeaderValue parsedValue, out Token t) { }

	// RVA: 0x1C0F684 Offset: 0x1C0F684 VA: 0x1C0F684
	internal static bool TryParse(string input, int minimalCount, out List<EntityTagHeaderValue> result) { }

	// RVA: 0x1C0F724 Offset: 0x1C0F724 VA: 0x1C0F724 Slot: 3
	public override string ToString() { }

	// RVA: 0x1C0F790 Offset: 0x1C0F790 VA: 0x1C0F790
	private static void .cctor() { }
}

// Namespace: System.Net.Http.Headers
