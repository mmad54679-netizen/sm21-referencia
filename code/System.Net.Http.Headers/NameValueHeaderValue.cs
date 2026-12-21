// namespace: System.Net.Http.Headers
// kind: class
// source: dump.cs lines 335908-335963

public class NameValueHeaderValue : ICloneable // TypeDefIndex: 5575
{
	// Fields
	internal string value; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDFAB90 Offset: 0xDFAB90 VA: 0xDFAB90
	private string <Name>k__BackingField; // 0x18

	// Properties
	public string Name { get; set; }
	public string Value { get; }

	// Methods

	// RVA: 0x1C0E19C Offset: 0x1C0E19C VA: 0x1C0E19C
	protected internal void .ctor(NameValueHeaderValue source) { }

	// RVA: 0x1C14EE8 Offset: 0x1C14EE8 VA: 0x1C14EE8
	internal void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB2FC Offset: 0xDFB2FC VA: 0xDFB2FC
	// RVA: 0x1C14EF0 Offset: 0x1C14EF0 VA: 0x1C14EF0
	public string get_Name() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB30C Offset: 0xDFB30C VA: 0xDFB30C
	// RVA: 0x1C14EF8 Offset: 0x1C14EF8 VA: 0x1C14EF8
	internal void set_Name(string value) { }

	// RVA: 0x1C14F00 Offset: 0x1C14F00 VA: 0x1C14F00
	public string get_Value() { }

	// RVA: 0x1C0D680 Offset: 0x1C0D680 VA: 0x1C0D680
	internal static NameValueHeaderValue Create(string name, string value) { }

	// RVA: 0x1C14F08 Offset: 0x1C14F08 VA: 0x1C14F08 Slot: 4
	private object System.ICloneable.Clone() { }

	// RVA: 0x1C14F68 Offset: 0x1C14F68 VA: 0x1C14F68 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1C14FE8 Offset: 0x1C14FE8 VA: 0x1C14FE8 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1C150E0 Offset: 0x1C150E0 VA: 0x1C150E0
	internal static bool TryParsePragma(string input, int minimalCount, out List<NameValueHeaderValue> result) { }

	// RVA: 0x1C0E558 Offset: 0x1C0E558 VA: 0x1C0E558
	internal static bool TryParseParameters(Lexer lexer, out List<NameValueHeaderValue> result, out Token t) { }

	// RVA: 0x1C15180 Offset: 0x1C15180 VA: 0x1C15180 Slot: 3
	public override string ToString() { }

	// RVA: 0x1C151FC Offset: 0x1C151FC VA: 0x1C151FC
	private static bool TryParseElement(Lexer lexer, out NameValueHeaderValue parsedValue, out Token t) { }
}

// Namespace: System.Net.Http.Headers
