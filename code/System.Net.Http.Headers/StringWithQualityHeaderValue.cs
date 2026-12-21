// namespace: System.Net.Http.Headers
// kind: class
// source: dump.cs lines 336446-336498

public class StringWithQualityHeaderValue : ICloneable // TypeDefIndex: 5595
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDFAC40 Offset: 0xDFAC40 VA: 0xDFAC40
	private Nullable<double> <Quality>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDFAC50 Offset: 0xDFAC50 VA: 0xDFAC50
	private string <Value>k__BackingField; // 0x20

	// Properties
	public Nullable<double> Quality { get; set; }
	public string Value { get; set; }

	// Methods

	// RVA: 0x1C1887C Offset: 0x1C1887C VA: 0x1C1887C
	private void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB45C Offset: 0xDFB45C VA: 0xDFB45C
	// RVA: 0x1C18884 Offset: 0x1C18884 VA: 0x1C18884
	public Nullable<double> get_Quality() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB46C Offset: 0xDFB46C VA: 0xDFB46C
	// RVA: 0x1C18890 Offset: 0x1C18890 VA: 0x1C18890
	private void set_Quality(Nullable<double> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB47C Offset: 0xDFB47C VA: 0xDFB47C
	// RVA: 0x1C18898 Offset: 0x1C18898 VA: 0x1C18898
	public string get_Value() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB48C Offset: 0xDFB48C VA: 0xDFB48C
	// RVA: 0x1C188A0 Offset: 0x1C188A0 VA: 0x1C188A0
	private void set_Value(string value) { }

	// RVA: 0x1C188A8 Offset: 0x1C188A8 VA: 0x1C188A8 Slot: 4
	private object System.ICloneable.Clone() { }

	// RVA: 0x1C188B0 Offset: 0x1C188B0 VA: 0x1C188B0 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1C1898C Offset: 0x1C1898C VA: 0x1C1898C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1C18A20 Offset: 0x1C18A20 VA: 0x1C18A20
	internal static bool TryParse(string input, int minimalCount, out List<StringWithQualityHeaderValue> result) { }

	// RVA: 0x1C18AC0 Offset: 0x1C18AC0 VA: 0x1C18AC0
	private static bool TryParseElement(Lexer lexer, out StringWithQualityHeaderValue parsedValue, out Token t) { }

	// RVA: 0x1C18D20 Offset: 0x1C18D20 VA: 0x1C18D20 Slot: 3
	public override string ToString() { }
}

// Namespace: System.Net.Http.Headers
