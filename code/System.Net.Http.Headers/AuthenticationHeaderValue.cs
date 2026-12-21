// namespace: System.Net.Http.Headers
// kind: class
// source: dump.cs lines 334301-334356

public class AuthenticationHeaderValue : ICloneable // TypeDefIndex: 5546
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDFAA20 Offset: 0xDFAA20 VA: 0xDFAA20
	private string <Parameter>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDFAA30 Offset: 0xDFAA30 VA: 0xDFAA30
	private string <Scheme>k__BackingField; // 0x18

	// Properties
	public string Parameter { get; set; }
	public string Scheme { get; set; }

	// Methods

	// RVA: 0x1C0B8F8 Offset: 0x1C0B8F8 VA: 0x1C0B8F8
	private void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFAF38 Offset: 0xDFAF38 VA: 0xDFAF38
	// RVA: 0x1C0B900 Offset: 0x1C0B900 VA: 0x1C0B900
	public string get_Parameter() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFAF48 Offset: 0xDFAF48 VA: 0xDFAF48
	// RVA: 0x1C0B908 Offset: 0x1C0B908 VA: 0x1C0B908
	private void set_Parameter(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFAF58 Offset: 0xDFAF58 VA: 0xDFAF58
	// RVA: 0x1C0B910 Offset: 0x1C0B910 VA: 0x1C0B910
	public string get_Scheme() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFAF68 Offset: 0xDFAF68 VA: 0xDFAF68
	// RVA: 0x1C0B918 Offset: 0x1C0B918 VA: 0x1C0B918
	private void set_Scheme(string value) { }

	// RVA: 0x1C0B920 Offset: 0x1C0B920 VA: 0x1C0B920 Slot: 4
	private object System.ICloneable.Clone() { }

	// RVA: 0x1C0B928 Offset: 0x1C0B928 VA: 0x1C0B928 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1C0B9F0 Offset: 0x1C0B9F0 VA: 0x1C0B9F0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1C0BA70 Offset: 0x1C0BA70 VA: 0x1C0BA70
	public static bool TryParse(string input, out AuthenticationHeaderValue parsedValue) { }

	// RVA: 0x1C0BCB0 Offset: 0x1C0BCB0 VA: 0x1C0BCB0
	internal static bool TryParse(string input, int minimalCount, out List<AuthenticationHeaderValue> result) { }

	// RVA: 0x1C0BB68 Offset: 0x1C0BB68 VA: 0x1C0BB68
	private static bool TryParseElement(Lexer lexer, out AuthenticationHeaderValue parsedValue, out Token t) { }

	// RVA: 0x1C0C0CC Offset: 0x1C0C0CC VA: 0x1C0C0CC Slot: 3
	public override string ToString() { }
}

// Namespace: System.Net.Http.Headers
